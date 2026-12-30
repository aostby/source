using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Tesseract;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>
    /// Leser teksten i utskrifter (PNG) fra Commodore/GEOS med Tesseract.
    /// Fordi GEOS tegner samme tegn med nøyaktig samme piksler hver gang,
    /// brukes flertallet av treffene for et tegnbilde til å rette enkeltfeil fra Tesseract.
    /// </summary>
    public static class PrintOcrController
    {
        private const string Language = "eng"; // Tegnsettet i GEOS er engelsk, æøå settes inn av GeosNorwegianText
        // Tesseract bommer på ulike tegn når bildet endres litt. Siden leses derfor med flere
        // varianter av ekstra strektykkelse og luft mellom tegnene, og flertallet avgjør.
        private static readonly (int Thicken, int Gap)[] Variants = { (0, 2), (1, 0), (1, 2), (1, 4), (1, 6), (2, 0), (2, 3) };
        private const int Margin = 20;
        private const string LookAlikes = "Il|1"; // Tegnes likt i GEOS, så her er det sammenhengen som avgjør

        private sealed class Glyph
        {
            public List<Point> Ink = new();
            public int Left, Right, Top, Bottom; // Right og Bottom er første kolonne/rad utenfor
            public string Key = string.Empty;
        }

        private sealed class Line
        {
            public int Top, Bottom, Baseline;
            public List<Glyph> Glyphs = new();
            public string[] Readings = Enumerable.Repeat(string.Empty, Variants.Length).ToArray();
            public string Text = string.Empty;
        }

        /// <summary>Leser filene i rekkefølge, og gir teksten med æøå på plass.</summary>
        public static string ReadText(IReadOnlyList<FileInfo> files, Action<string>? progress = null)
        {
            string tessdata = Path.Combine(FindRoot(Path.Combine("Resources", "tessdata", $"{Language}.traineddata")), "Resources", "tessdata");
            // Uten denne finner ikke Tesseract DLL-ene når programmet er publisert som én exe-fil
            TesseractEnviornment.CustomSearchPath = FindRoot(Path.Combine(Environment.Is64BitProcess ? "x64" : "x86", "tesseract50.dll"));
            var pages = files.Select(FindLines).ToList();
            int done = 0, total = Variants.Length * pages.Count;
            Parallel.For(0, Variants.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, variant =>
            {
                using var engine = new TesseractEngine(tessdata, Language, EngineMode.LstmOnly);
                foreach (var page in pages)
                {
                    ReadPage(engine, page, variant);
                    progress?.Invoke($"Reading text from {files.Count} file(s): {100 * Interlocked.Increment(ref done) / total} %");
                }
            });

            CorrectByVote(pages.SelectMany(p => p).ToList(), LoadFont(tessdata));
            return string.Join(Environment.NewLine, pages.Select(p => GeosNorwegianText.Convert(Layout(p))));
        }

        /// <summary>Kjente tegnbilder i GEOS-skriften, så også tall og andre sjeldne tegn blir riktige.</summary>
        private static Dictionary<string, string> LoadFont(string tessdata)
        {
            var file = Path.Combine(tessdata, "geos-glyphs.txt");
            if (!File.Exists(file)) return new();
            return File.ReadAllLines(file)
                .Where(l => l.Length > 17 && !l.StartsWith("//"))
                .ToDictionary(l => l[..16], l => l[17..]);
        }

        /// <summary>Finner mappen der filen ligger, enten ved siden av exe-filen eller der den er pakket ut.</summary>
        private static string FindRoot(string relativePath)
        {
            var roots = new[] { Path.GetDirectoryName(Environment.ProcessPath), AppContext.BaseDirectory, Environment.CurrentDirectory };
            foreach (var root in roots)
            {
                if (!string.IsNullOrEmpty(root) && File.Exists(Path.Combine(root, relativePath))) return root;
            }
            throw new FileNotFoundException($"{relativePath} was not found.");
        }

        private static List<Line> FindLines(FileInfo file)
        {
            var ink = LoadInk(file);
            int height = ink.GetLength(0), width = ink.GetLength(1);
            var lines = new List<Line>();

            bool HasInk(int row)
            {
                for (int x = 0; x < width; x++) if (ink[row, x]) return true;
                return false;
            }

            for (int y = 0; y < height; y++)
            {
                if (!HasInk(y)) continue;
                int top = y;
                while (y < height && HasInk(y)) y++;
                lines.Add(FindGlyphs(ink, top, y));
            }
            return lines;
        }

        private static void ReadPage(TesseractEngine engine, List<Line> lines, int variant)
        {
            if (lines.Count == 0) return;
            using var bitmap = DrawPage(lines, Variants[variant].Thicken, Variants[variant].Gap);
            using var stream = new MemoryStream();
            bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            using var pix = Pix.LoadFromMemory(stream.ToArray());
            using var page = engine.Process(pix, PageSegMode.SingleBlock);
            using var iterator = page.GetIterator();
            iterator.Begin();
            do
            {
                if (!iterator.TryGetBoundingBox(PageIteratorLevel.TextLine, out var box)) continue;
                var text = Normalize(iterator.GetText(PageIteratorLevel.TextLine) ?? string.Empty);
                int middle = (box.Y1 + box.Y2) / 2;
                var line = lines.MinBy(l => Math.Abs((l.Top + l.Bottom) / 2 - middle))!;
                line.Readings[variant] = $"{line.Readings[variant]} {text}".Trim();
            } while (iterator.Next(PageIteratorLevel.TextLine));
        }

        /// <summary>
        /// Deler linjen i tegn: sammenhengende blekk, der deler som står over hverandre (i, j, :) hører sammen.
        /// </summary>
        private static Line FindGlyphs(bool[,] ink, int top, int bottom)
        {
            int width = ink.GetLength(1);
            var glyphs = new List<Glyph>();
            var seen = new bool[bottom - top, width];
            for (int x = 0; x < width; x++)
                for (int y = top; y < bottom; y++)
                {
                    if (!ink[y, x] || seen[y - top, x]) continue;
                    var part = new Glyph();
                    var queue = new Queue<Point>();
                    queue.Enqueue(new Point(x, y));
                    seen[y - top, x] = true;
                    while (queue.TryDequeue(out var p))
                    {
                        part.Ink.Add(p);
                        for (int ny = Math.Max(top, p.Y - 1); ny <= Math.Min(bottom - 1, p.Y + 1); ny++)
                            for (int nx = Math.Max(0, p.X - 1); nx <= Math.Min(width - 1, p.X + 1); nx++)
                                if (ink[ny, nx] && !seen[ny - top, nx])
                                {
                                    seen[ny - top, nx] = true;
                                    queue.Enqueue(new Point(nx, ny));
                                }
                    }
                    Measure(part);

                    var above = glyphs.LastOrDefault(g =>
                        Math.Min(g.Right, part.Right) - Math.Max(g.Left, part.Left) > 0.6 * Math.Min(g.Right - g.Left, part.Right - part.Left));
                    if (above == null) glyphs.Add(part);
                    else { above.Ink.AddRange(part.Ink); Measure(above); }
                }

            glyphs = glyphs.OrderBy(g => g.Left + g.Right).ToList();
            int baseline = glyphs.GroupBy(g => g.Bottom).OrderByDescending(g => g.Count()).First().Key;
            int normalHeight = glyphs.Select(g => g.Bottom - g.Top).OrderBy(h => h).ElementAt(glyphs.Count / 2);
            foreach (var glyph in glyphs)
                glyph.Key = Punctuation(glyph, baseline, normalHeight)?.ToString() ?? GlyphKey(glyph, baseline);

            // Et anførselstegn er to like streker øverst på linjen
            for (int i = 0; i + 1 < glyphs.Count; i++)
            {
                var (a, b) = (glyphs[i], glyphs[i + 1]);
                if (a.Key != b.Key || a.Bottom >= top + (baseline - top) / 2 || b.Left - a.Right > a.Right - a.Left + 2) continue;
                a.Ink.AddRange(b.Ink);
                Measure(a);
                a.Key = "\"";
                glyphs.RemoveAt(i + 1);
            }
            return new Line { Top = top, Bottom = bottom, Baseline = baseline, Glyphs = glyphs };
        }

        private static void Measure(Glyph glyph)
        {
            glyph.Left = glyph.Ink.Min(p => p.X);
            glyph.Right = glyph.Ink.Max(p => p.X) + 1;
            glyph.Top = glyph.Ink.Min(p => p.Y);
            glyph.Bottom = glyph.Ink.Max(p => p.Y) + 1;
        }

        /// <summary>Punktum, komma, kolon og semikolon er så små at formen er sikrere enn Tesseract.</summary>
        private static char? Punctuation(Glyph glyph, int baseline, int normalHeight)
        {
            if (glyph.Right - glyph.Left > normalHeight * 0.6 || glyph.Bottom < baseline) return null;
            var rows = glyph.Ink.Select(p => p.Y).Distinct().OrderBy(y => y).ToList();
            int gapAt = Enumerable.Range(1, rows.Count - 1).FirstOrDefault(i => rows[i] - rows[i - 1] > 1);
            if (Math.Max(gapAt, rows.Count - gapAt) > normalHeight * 0.45) return null;
            bool below = glyph.Bottom > baseline;
            return gapAt > 0 ? (below ? ';' : ':') : (below ? ',' : '.');
        }

        /// <summary>Samme tegn i samme skrift gir alltid samme nøkkel.</summary>
        private static string GlyphKey(Glyph glyph, int baseline)
        {
            var points = glyph.Ink.Select(p => (Y: p.Y - baseline, X: p.X - glyph.Left)).Order();
            var hash = SHA256.HashData(Encoding.ASCII.GetBytes(string.Join(' ', points.Select(p => $"{p.X},{p.Y}"))));
            return Convert.ToHexString(hash, 0, 8);
        }

        /// <summary>Tegner siden på nytt, med tykkere strek og ekstra luft mellom tegnene.</summary>
        private static Bitmap DrawPage(List<Line> lines, int thicken, int gap)
        {
            int height = lines[^1].Bottom + thicken + Margin;
            int width = lines.Max(l => l.Glyphs.Max(g => g.Right) + l.Glyphs.Count * gap) + 2 * Margin;
            var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);
                foreach (var line in lines)
                    for (int i = 0; i < line.Glyphs.Count; i++)
                        foreach (var p in line.Glyphs[i].Ink)
                            g.FillRectangle(Brushes.Black, p.X + i * gap + Margin, p.Y, 1, 1 + thicken);
            }
            return bitmap;
        }

        /// <summary>Svart/hvitt-bilde der mellomrommene mellom punktradene fra skriveren er fylt igjen.</summary>
        private static bool[,] LoadInk(FileInfo file)
        {
            using var source = new Bitmap(file.FullName);
            int width = source.Width, height = source.Height;
            using var flat = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(flat))
            {
                g.Clear(Color.White);
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(source, new Rectangle(0, 0, width, height), 0, 0, width, height, GraphicsUnit.Pixel);
            }

            var data = flat.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var pixels = new int[width * height];
            try { Marshal.Copy(data.Scan0, pixels, 0, pixels.Length); }
            finally { flat.UnlockBits(data); }

            var dots = new bool[height, width];
            for (int i = 0; i < pixels.Length; i++)
            {
                // Mørkeste fargekanal: får med fargede utskrifter, men ikke de grå kantene rundt punktene
                var color = Color.FromArgb(pixels[i]);
                dots[i / width, i % width] = Math.Min(color.R, Math.Min(color.G, color.B)) < 128;
            }

            // Vanligste avstand mellom punktradene
            var distances = new int[5];
            for (int x = 0; x < width; x++)
                for (int y = 0, last = -10; y < height; y++)
                {
                    if (!dots[y, x]) continue;
                    if (y - last < distances.Length) distances[y - last]++;
                    last = y;
                }
            int pitch = Math.Max(1, Array.IndexOf(distances, distances.Max()));

            var ink = new bool[height, width];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    if (dots[y, x])
                        for (int k = 0; k < pitch && y + k < height; k++)
                        {
                            ink[y + k, x] = true;
                            if (x + 1 < width) ink[y + k, x + 1] = true;
                        }
            return ink;
        }

        private static string Normalize(string text)
        {
            text = text.Trim().Replace('“', '"').Replace('”', '"').Replace('‘', '\'').Replace('’', '\'').Replace('—', '-').Replace('–', '-');
            return string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        private static void CorrectByVote(List<Line> lines, Dictionary<string, string> font)
        {
            // Første runde bruker bare lesninger der antall tegn stemmer, neste runde alle
            var known = Vote(lines, null, font);
            for (int round = 0; round < 2; round++) known = Vote(lines, known, font);

            foreach (var line in lines)
            {
                var readings = line.Readings.Where(r => r.Length > 0).Select(r => Align(line.Glyphs, r, known)).ToList();
                if (readings.Count == 0) continue;
                int Gap(int i) => line.Glyphs[i].Left - line.Glyphs[i - 1].Right;
                bool SpaceRead(int i) => readings.Count(r => r[i].SpaceBefore) * 2 > readings.Count;
                var gaps = Enumerable.Range(1, line.Glyphs.Count - 1).Where(SpaceRead).Select(Gap).Order().ToList();
                int wordGap = gaps.Count > 0 ? gaps[gaps.Count / 2] : int.MaxValue;

                var text = new StringBuilder();
                for (int i = 0; i < line.Glyphs.Count; i++)
                {
                    var value = known.GetValueOrDefault(line.Glyphs[i].Key, string.Empty);
                    if (IsLookAlike(value))
                        value = readings.Select(r => r[i].Text).Where(IsLookAlike).GroupBy(t => t).MaxBy(g => g.Count())?.Key ?? value;
                    if (i > 0 && (SpaceRead(i) || Gap(i) >= wordGap)) text.Append(' ');
                    text.Append(value);
                }
                line.Text = text.ToString().Trim();
            }
        }

        private static bool IsLookAlike(string text) => text.Length == 1 && LookAlikes.Contains(text[0]);

        /// <summary>Finner hva hvert tegnbilde oftest er lest som.</summary>
        private static Dictionary<string, string> Vote(List<Line> lines, Dictionary<string, string>? known, Dictionary<string, string> font)
        {
            var votes = new Dictionary<string, Dictionary<string, int>>();
            foreach (var line in lines)
                foreach (var reading in line.Readings)
                {
                    if (reading.Length == 0 || known == null && reading.Count(c => c != ' ') != line.Glyphs.Count) continue;
                    var aligned = Align(line.Glyphs, reading, known ?? font);
                    for (int i = 0; i < aligned.Length; i++)
                    {
                        if (!votes.TryGetValue(line.Glyphs[i].Key, out var count)) votes[line.Glyphs[i].Key] = count = new();
                        count[aligned[i].Text] = count.GetValueOrDefault(aligned[i].Text) + 1;
                    }
                }

            var result = votes.ToDictionary(v => v.Key, v => v.Value.MaxBy(c => c.Value).Key);
            foreach (var (key, value) in font) result[key] = value;
            foreach (char c in ".,:;\"") result[c.ToString()] = c.ToString(); // Kjent på formen
            return result;
        }

        /// <summary>
        /// Fordeler teksten på tegnbildene. Tegn til overs legges til tegnbildet foran,
        /// slik at to bokstaver som henger sammen også blir med.
        /// </summary>
        private static (string Text, bool SpaceBefore)[] Align(List<Glyph> glyphs, string reading, Dictionary<string, string> known)
        {
            var chars = new List<(char Char, bool SpaceBefore)>();
            for (int i = 0; i < reading.Length; i++)
                if (reading[i] != ' ') chars.Add((reading[i], i > 0 && reading[i - 1] == ' '));

            int Mismatch(int g, int c)
            {
                if (!known.TryGetValue(glyphs[g].Key, out var k)) return 1;
                var ch = chars[c].Char.ToString();
                return k == ch || IsLookAlike(k) && IsLookAlike(ch) ? 0 : 2;
            }

            var cost = new int[glyphs.Count + 1, chars.Count + 1];
            for (int g = 0; g <= glyphs.Count; g++)
                for (int c = 0; c <= chars.Count; c++)
                    cost[g, c] = g == 0 || c == 0
                        ? 2 * (g + c)
                        : Math.Min(cost[g - 1, c - 1] + Mismatch(g - 1, c - 1), Math.Min(cost[g - 1, c], cost[g, c - 1]) + 2);

            var result = Enumerable.Repeat((Text: string.Empty, SpaceBefore: false), glyphs.Count).ToArray();
            for (int g = glyphs.Count, c = chars.Count; c > 0;)
            {
                // Tegn til overs prøves først, så "gj" havner samlet på tegnbildet sitt
                if (cost[g, c] == cost[g, c - 1] + 2)
                {
                    c--;
                    int owner = Math.Max(g - 1, 0);
                    result[owner].Text = chars[c].Char + result[owner].Text;
                }
                else if (g > 0 && cost[g, c] == cost[g - 1, c - 1] + Mismatch(g - 1, c - 1))
                {
                    g--; c--;
                    result[g] = (chars[c].Char + result[g].Text, chars[c].SpaceBefore);
                }
                else g--;
            }
            return result;
        }

        /// <summary>Setter linjene sammen, med blanke linjer der det er luft i utskriften.</summary>
        private static string Layout(List<Line> lines)
        {
            lines = lines.Where(l => l.Text.Length > 0).ToList();
            var steps = lines.Zip(lines.Skip(1), (a, b) => b.Baseline - a.Baseline).OrderBy(s => s).ToList();
            double pitch = steps.Count > 0 ? steps[steps.Count / 2] : 1;
            var text = new StringBuilder();
            for (int i = 0; i < lines.Count; i++)
            {
                if (i > 0 && lines[i].Baseline - lines[i - 1].Baseline > 1.6 * pitch) text.AppendLine();
                text.AppendLine(lines[i].Text);
            }
            return text.ToString();
        }
    }
}
