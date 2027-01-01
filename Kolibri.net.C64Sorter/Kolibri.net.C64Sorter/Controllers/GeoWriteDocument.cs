using System.Text;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>
    /// Et geoWrite-dokument: tekst med skrift, størrelse, stil og avsnittsoppsett.
    /// Bilder leses ikke, men stedet der de står blir markert.
    /// </summary>
    public sealed class GeoWriteDocument
    {
        public const char PageBreak = '\f';
        public const char Picture = '\uFFFC';

        [Flags]
        public enum Style { Plain = 0, Subscript = 2, Superscript = 4, Outline = 8, Italic = 16, Reverse = 32, Bold = 64, Underline = 128 }

        public sealed record Format(int FontId, int Size, Style Style);

        /// <summary>Marger og tabulatorer i punkter, 80 per tomme.</summary>
        public sealed record Ruler(int Left, int Right, int FirstLine, int[] Tabs, int Justification, int Spacing);

        public sealed record Run(string Text, Format Format);

        public sealed class Paragraph
        {
            public Ruler Ruler = DefaultRuler;
            public List<Run> Runs = new();
        }

        private static readonly Ruler DefaultRuler = new(0, 479, 0, Array.Empty<int>(), 0, 0);
        private static readonly Format DefaultFormat = new(0, 9, Style.Plain);

        // Post 0-60 er sidene, 61 er topptekst og 62 er bunntekst
        private const int HeaderRecord = 61, FooterRecord = 62;

        public string Name { get; }
        private readonly bool _norwegianCodes, _norwegianKeys;
        public List<Paragraph> Header { get; }
        public List<Paragraph> Body { get; }
        public List<Paragraph> Footer { get; }

        public GeoWriteDocument(GeosDiskImage disk, GeosFile file)
        {
            var records = disk.ReadRecords(file);
            bool oldVersion = file.ClassName.Contains("V1.");
            // En side slutter gjerne midt i et avsnitt, så sidene leses som én sammenhengende tekst
            Body = Read(records.Take(HeaderRecord), oldVersion);
            Header = Read(records.Skip(HeaderRecord).Take(1), oldVersion);
            Footer = Read(records.Skip(FooterRecord).Take(1), oldVersion);

            string all = PlainText(Header.Concat(Body).Concat(Footer));
            _norwegianCodes = GeosNorwegianText.UsesNorwegianCodes(all);
            // Et gammelt dokument kan være skrevet videre på med norsk tegnsett, og har da begge deler
            _norwegianKeys = GeosNorwegianText.LooksNorwegian(_norwegianCodes ? GeosNorwegianText.FromNorwegianCodes(all) : all);
            Name = _norwegianCodes ? GeosNorwegianText.FromNorwegianCodes(file.Name) : file.Name;
        }

        private static List<Paragraph> Read(IEnumerable<byte[]?> pages, bool oldVersion)
        {
            var paragraphs = new List<Paragraph> { new() };
            var text = new StringBuilder();
            var format = DefaultFormat;

            void Flush()
            {
                if (text.Length > 0) paragraphs[^1].Runs.Add(new Run(text.ToString(), format));
                text.Clear();
            }

            void SetRuler(Ruler ruler)
            {
                if (text.Length == 0 && paragraphs[^1].Runs.Count == 0) paragraphs[^1].Ruler = ruler;
            }

            foreach (var page in pages)
            {
                if (page == null) continue;
                int Word(int at) => at + 1 < page.Length ? page[at] | page[at + 1] << 8 : 0;
                int i = 0;
                if (oldVersion)
                {
                    // Versjon 1 har bare marger og tabulatorer, én gang først på siden
                    SetRuler(new Ruler(Word(0), Word(2), Word(0), Tabs(Word, 4), 0, 0));
                    i = 20;
                }
                while (i < page.Length && page[i] != 0)
                {
                    byte code = page[i];
                    switch (code)
                    {
                        case 16: // Bilde
                            text.Append(Picture);
                            i += 5;
                            break;
                        case 17: // Avsnittsoppsett
                            int layout = i + 23 < page.Length ? page[i + 23] : 0;
                            SetRuler(new Ruler(Word(i + 1), Word(i + 3), Word(i + 21), Tabs(Word, i + 5), layout & 3, layout >> 2 & 3));
                            i += 27;
                            break;
                        case 23: // Skrift og stil
                            Flush();
                            format = new Format(Word(i + 1) >> 6, Word(i + 1) & 63, (Style)(i + 3 < page.Length ? page[i + 3] : 0));
                            i += 4;
                            break;
                        case 13:
                            Flush();
                            paragraphs.Add(new Paragraph { Ruler = paragraphs[^1].Ruler });
                            i++;
                            break;
                        default:
                            if (code == 9 || code == 12 || code >= 32 && code < 127) text.Append((char)code);
                            i++;
                            break;
                    }
                }
            }
            Flush();
            while (paragraphs.Count > 0 && paragraphs[^1].Runs.All(r => r.Text.Trim(' ', '\t').Length == 0)) paragraphs.RemoveAt(paragraphs.Count - 1);
            return paragraphs;
        }

        private static int[] Tabs(Func<int, int> word, int at) =>
            Enumerable.Range(0, 8).Select(n => word(at + 2 * n) & 0x7FFF).Distinct().Order().ToArray();

        private static string PlainText(IEnumerable<Paragraph> paragraphs) =>
            string.Join('\n', paragraphs.Select(p => string.Concat(p.Runs.Select(r => r.Text))));

        /// <summary>Om teksten ser ut til å være norsk, skrevet med norsk tegnsett eller med norske taster i det engelske.</summary>
        public bool LooksNorwegian => _norwegianCodes || _norwegianKeys;

        public string ToText(bool norwegian)
        {
            string Part(List<Paragraph> part) => PlainText(norwegian ? Norwegian(part) : part);
            var parts = new[] { Part(Header).Replace("PAGE", "1"), Part(Body), Part(Footer).Replace("PAGE", "1") }.Where(p => p.Trim().Length > 0);
            return string.Join("\n\n", parts)
                .Replace(PageBreak.ToString(), "\n")
                .Replace(Picture.ToString(), "[picture]")
                .Replace("\n", Environment.NewLine) + Environment.NewLine;
        }

        public string ToRtf(bool norwegian) => GeoWriteRtf.Create(
            norwegian ? Norwegian(Header) : Header,
            norwegian ? Norwegian(Body) : Body,
            norwegian ? Norwegian(Footer) : Footer);

        internal GeoWriteRtf.PrintParts ToPrint(bool norwegian) => GeoWriteRtf.CreateForPrint(
            norwegian ? Norwegian(Header) : Header,
            norwegian ? Norwegian(Body) : Body,
            norwegian ? Norwegian(Footer) : Footer);

        /// <summary>Setter inn æøå. Reglene ser på hele teksten, så den gjøres om samlet og deles opp igjen.</summary>
        private List<Paragraph> Norwegian(List<Paragraph> paragraphs)
        {
            string text = PlainText(paragraphs);
            if (_norwegianCodes) text = GeosNorwegianText.FromNorwegianCodes(text);
            if (_norwegianKeys || !_norwegianCodes) text = GeosNorwegianText.InsertLetters(text);
            int at = 0;
            var result = new List<Paragraph>();
            foreach (var paragraph in paragraphs)
            {
                var copy = new Paragraph { Ruler = paragraph.Ruler };
                foreach (var run in paragraph.Runs)
                {
                    copy.Runs.Add(run with { Text = text.Substring(at, run.Text.Length) });
                    at += run.Text.Length;
                }
                at++; // Linjeskiftet
                result.Add(copy);
            }
            return result;
        }
    }
}
