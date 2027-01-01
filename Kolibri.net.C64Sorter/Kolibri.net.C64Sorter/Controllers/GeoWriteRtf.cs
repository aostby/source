using System.Text;
using System.Text.RegularExpressions;
using static Kolibri.net.C64Sorter.Controllers.GeoWriteDocument;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>Skriver et geoWrite-dokument som RTF, med skriftene i Resources\Fonts og ellers Windows-skrifter som ligner.</summary>
    internal static class GeoWriteRtf
    {
        private const int PaperWidth = 11906, PaperHeight = 16838; // A4

        /// <summary>Name er skriften i Resources\Fonts, og Fallback er den Word bruker når den ikke er installert.</summary>
        private sealed record Font(string Name, string? Fallback = null);

        private static readonly Font DefaultFont = new("Berkelium 64", "Verdana"); // BSW, systemskriften

        /// <summary>En skrift fra GEOS-disken. Den er tegnet for hver størrelse, og har derfor én skrift per størrelse.
        /// Substitute er en fri skrift som følger med, og brukes når skriften fra GEOS ikke gjør det.</summary>
        private sealed record GeosFont(string Name, string? Substitute, string Fallback, params int[] Sizes);

        private static readonly GeosFont NorthGate = new("North Gate", "Athene", "Rockwell", 18);                // Athens
        private static readonly GeosFont Wheeler = new("Wheeler", "Torrance", "Rockwell", 9, 12, 14, 18, 24);      // Toronto

        private static readonly Dictionary<int, GeosFont> DiskFonts = new()
        {
            [1] = new("University", null, "Verdana", 6, 10, 12, 14, 18, 24),  // Geneva
            [4] = new("Dwinelle", "Liverpool", "Old English Text MT", 18),           // London, gotisk
            [6] = new("Tolman", "Los Altos", "Segoe Print", 12, 24),                 // Los Angeles, håndskrift
            [15] = new("Durant", null, "Georgia", 10, 12, 18, 24),            // New York
            [16] = new("Telegraph", "Sanfrisco", "Comic Sans MS", 18),               // San Francisco
            [24] = new("Putnam", "Parc Place", "Palatino Linotype", 12, 24),          // Palo Alto
            [25] = new("LeConte", "ChicagoFLF", "Arial Black", 12, 18),               // Chicago
            [56] = Wheeler,
            [60] = NorthGate,
            [201] = NorthGate,
            [242] = Wheeler,
        };

        // GEOS-skrifter som ikke er laget for Windows
        private static readonly Dictionary<int, Font> WindowsFonts = new()
        {
            [2] = new("Arial"),           // California
            [3] = new("Times New Roman"), // Roma
            [5] = new("Consolas"),        // Cory
            [26] = new("Lucida Console"), // Commodore
        };

        // Nettadresser og e-post. Skilletegn til slutt hører til setningen, ikke adressen
        private static readonly Regex Link = new(
            @"(?:https?://|www\.)[^\s""<>{}\\]*[\w/#=&~]|\b[\w.+\-]+@[\w\-]+(?:\.[\w\-]+)*\.[a-z]{2,}\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>Den første adressen i teksten, eller null.</summary>
        public static Uri? FindLink(string? text)
        {
            var match = Link.Match(text ?? string.Empty);
            if (!match.Success) return null;
            string address = match.Value;
            if (!address.Contains("://")) address = (address.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? "http://" : "mailto:") + address;
            return Uri.TryCreate(address, UriKind.Absolute, out var uri) ? uri : null;
        }

        /// <summary>Delene av et dokument som skal skrives ut. Hver del av Body begynner på en ny side, og Width er i twips.</summary>
        public sealed record PrintParts(Func<int, string>? Header, List<string> Body, Func<int, string>? Footer, int Width);

        public static PrintParts CreateForPrint(List<Paragraph> header, List<Paragraph> body, List<Paragraph> footer)
        {
            var (fonts, width, scale) = LayoutOf(header.Concat(body).Concat(footer).ToList());
            string Part(List<Paragraph> part) => Start(fonts) + Paragraphs(part, fonts, width, scale) + "}";
            Func<int, string>? OnPage(List<Paragraph> part)
            {
                if (!HasText(part)) return null;
                string rtf = Part(part);
                return page => rtf.Replace("PAGE", page.ToString());
            }
            return new(OnPage(header), SplitPages(body).Select(Part).ToList(), OnPage(footer), width);
        }

        /// <summary>Deler teksten ved sideskiftene.</summary>
        private static List<List<Paragraph>> SplitPages(List<Paragraph> paragraphs)
        {
            var pages = new List<List<Paragraph>> { new() };
            foreach (var paragraph in paragraphs)
            {
                var current = new Paragraph { Ruler = paragraph.Ruler };
                bool split = false;
                foreach (var run in paragraph.Runs)
                {
                    var texts = run.Text.Split(PageBreak);
                    for (int i = 0; i < texts.Length; i++)
                    {
                        if (i > 0)
                        {
                            pages[^1].Add(current);
                            pages.Add(new());
                            current = new Paragraph { Ruler = paragraph.Ruler };
                            split = true;
                        }
                        if (texts[i].Length > 0) current.Runs.Add(run with { Text = texts[i] });
                    }
                }
                // Linjeskiftet rett etter et sideskift skal ikke gi en tom linje øverst på neste side
                if (!split || current.Runs.Count > 0) pages[^1].Add(current);
            }
            if (pages.Count > 1 && pages[^1].Count == 0) pages.RemoveAt(pages.Count - 1);
            return pages;
        }

        private static (List<Font> Fonts, int Width, int Scale) LayoutOf(List<Paragraph> all)
        {
            var fonts = all.SelectMany(p => p.Runs).Select(r => FontOf(r.Format)).Append(DefaultFont).Distinct().ToList();
            int dots = Math.Clamp(all.Select(p => p.Ruler.Right + 1).DefaultIfEmpty(480).Max(), 240, 640);
            // geoWrite regner 80 punkter per tomme. Smale dokumenter er satt opp for skrivere med 60, som MPS-801
            int scale = 1440 / (dots <= 320 ? 60 : 80);
            return (fonts, dots * scale, scale);
        }

        private static StringBuilder Start(List<Font> fonts)
        {
            var rtf = new StringBuilder(@"{\rtf1\ansi\ansicpg1252\deff0{\fonttbl");
            for (int i = 0; i < fonts.Count; i++) 
                rtf.Append($@"{{\f{i}\fnil {(fonts[i].Fallback is { } other ? $@"{{\*\falt {other}}}" : "")}{fonts[i].Name};}}");
            rtf.Append(@"}{\colortbl;\red0\green0\blue0;\red255\green255\blue255;\red0\green0\blue238;}").AppendLine();
            return rtf;
        }

        public static string Create(List<Paragraph> header, List<Paragraph> body, List<Paragraph> footer)
        {
            var (fonts, width, scale) = LayoutOf(header.Concat(body).Concat(footer).ToList());
            int margin = (PaperWidth - width) / 2;
            var rtf = Start(fonts);
            rtf.Append($@"\paperw{PaperWidth}\paperh{PaperHeight}\margl{margin}\margr{margin}\margt1134\margb1134").AppendLine();
            if (HasText(header)) rtf.Append(@"{\header ").Append(WithPageNumber(Paragraphs(header, fonts, width, scale))).AppendLine("}");
            if (HasText(footer)) rtf.Append(@"{\footer ").Append(WithPageNumber(Paragraphs(footer, fonts, width, scale))).AppendLine("}");
            return rtf.Append(Paragraphs(body, fonts, width, scale)).Append('}').ToString();
        }

        // geoWrite bytter ut ordet PAGE i topp- og bunntekst med sidetallet
        private static string WithPageNumber(string rtf) => rtf.Replace("PAGE", @"{\chpgn}");

        private static bool HasText(List<Paragraph> paragraphs) => paragraphs.Any(p => p.Runs.Any(r => r.Text.Trim().Length > 0));

        private static Font FontOf(Format format)
        {
            if (!DiskFonts.TryGetValue(format.FontId, out var font)) return WindowsFonts.GetValueOrDefault(format.FontId, DefaultFont);
            string name = $"GEOS {font.Name} {font.Sizes.MinBy(size => Math.Abs(size - format.Size))}";
            if (GeosFonts.Has(name)) return new(name, font.Fallback);
            return font.Substitute != null ? new(font.Substitute, font.Fallback) : new(font.Fallback);
        }

        /// <summary>Skriftstørrelsen i halve punkter. En GEOS-størrelse er høyden i punkter på skjermen, men Berkelium har 10 for BSW 9.</summary>
        private static int HalfPoints(Format format, int scale)
        {
            double height = FontOf(format) == DefaultFont ? format.Size * 10 / 9.0 : format.Size;
            return (int)Math.Round(Math.Max(6, height) * scale / 10);
        }

        private static string Paragraphs(List<Paragraph> paragraphs, List<Font> fonts, int width, int scale)
        {
            var rtf = new StringBuilder();
            foreach (var paragraph in paragraphs)
            {
                var ruler = paragraph.Ruler;
                rtf.Append(@"\pard").Append(ruler.Justification switch { 1 => @"\qc", 2 => @"\qr", 3 => @"\qj", _ => @"\ql" });
                rtf.Append($@"\li{ruler.Left * scale}\fi{(ruler.FirstLine - ruler.Left) * scale}");
                rtf.Append($@"\ri{Math.Max(0, width - (ruler.Right + 1) * scale)}");
                if (ruler.Spacing > 0) rtf.Append($@"\sl{(ruler.Spacing == 1 ? 360 : 480)}\slmult1");
                // geoWrite legger ubrukte tabulatorer på høyre marg
                foreach (int tab in ruler.Tabs.Where(t => t > 0 && t < ruler.Right)) rtf.Append($@"\tx{tab * scale}");
                foreach (var run in paragraph.Runs) AppendRun(rtf, run, fonts, scale);
                rtf.AppendLine(@"\par");
            }
            return rtf.ToString();
        }

        private static void AppendRun(StringBuilder rtf, Run run, List<Font> fonts, int scale)
        {
            var style = run.Format.Style;
            rtf.Append($@"{{\f{fonts.IndexOf(FontOf(run.Format))}\fs{HalfPoints(run.Format, scale)}");
            if (style.HasFlag(Style.Bold)) rtf.Append(@"\b");
            if (style.HasFlag(Style.Italic)) rtf.Append(@"\i");
            if (style.HasFlag(Style.Underline)) rtf.Append(@"\ul");
            if (style.HasFlag(Style.Outline)) rtf.Append(@"\outl");
            if (style.HasFlag(Style.Superscript)) rtf.Append(@"\super");
            if (style.HasFlag(Style.Subscript)) rtf.Append(@"\sub");
            if (style.HasFlag(Style.Reverse)) rtf.Append(@"\cf2\highlight1");
            rtf.Append(' ');
            int at = 0;
            foreach (Match match in Link.Matches(run.Text))
            {
                if (FindLink(match.Value) is not { } uri) continue;
                AppendText(rtf, run.Text[at..match.Index]);
                rtf.Append(@"{\field{\*\fldinst{HYPERLINK """).Append(uri.AbsoluteUri).Append(@"""}}{\fldrslt{\ul\cf3 ");
                AppendText(rtf, match.Value);
                rtf.Append("}}}");
                at = match.Index + match.Length;
            }
            AppendText(rtf, run.Text[at..]);
            rtf.Append('}');
        }

        private static void AppendText(StringBuilder rtf, string text)
        {
            foreach (char c in text)
                rtf.Append(c switch
                {
                    '\\' or '{' or '}' => $@"\{c}",
                    '\t' => @"\tab ",
                    PageBreak => @"\page ",
                    Picture => "[picture]",
                    > '\x7f' => $@"\u{(short)c}?",
                    _ => c.ToString()
                });
        }
    }
}
