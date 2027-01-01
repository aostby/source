using System.Text.RegularExpressions;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>
    /// Gjør om tekst skrevet med engelsk tegnsett i GEOS til norsk.
    /// Uten norsk tegnsett i GEOS gir de norske tastene @ (å), : (ø) og ; (æ). Kolon og semikolon som skilletegn beholdes.
    /// Med programmet NORSK på GEOS-disken lagres æøå som { | } og ÆØÅ som [ \ ] (norsk ISO 646).
    /// </summary>
    public static class GeosNorwegianText
    {
        // Ord som slutter på ø, der ":" ellers ville blitt lest som et vanlig kolon
        private const string WordsEndingInOe = "sj|sn|k|t|d|fr|str|br|r|m|milj|t|gj|bed|s|ti|adj";

        public static string Convert(string text)
        {
            // Stor I og liten l er like i GEOS
            text = Regex.Replace(text, @"(?<!\S)[|l](?=\s|$)", "I", RegexOptions.Multiline);
            text = text.Replace('|', 'l');
            text = Regex.Replace(text, @"\bI(?=[@aeouy])", "l");
            text = Regex.Replace(text, @"\bl(?=[bcdfgkmnpqrstvwxz])", "I");

            // En avkuttet g nederst på siden ligner q
            text = Regex.Replace(text, @"(?<=\p{Ll})q(?!u)", "g");

            return InsertLetters(text);
        }

        private const string Codes = @"[\]{|}", Letters = "ÆØÅæøå";

        /// <summary>Om teksten er skrevet med norsk tegnsett i GEOS. Da er @ : ; vanlige tegn, og [ \ ] { | } er bokstaver.</summary>
        public static bool UsesNorwegianCodes(string text) =>
            Regex.IsMatch(text, @"\p{L}[{|}]|[{|}]\p{L}|(?<!\S)}(?!\S)|(?<=\p{Lu})\\(?=\p{Lu})") && !LooksGerman(text);

        /// <summary>Tysk GEOS bruker de samme tegnene til äöü, så vanlige småord avgjør språket.</summary>
        private static bool LooksGerman(string text)
        {
            int Words(string words) => Regex.Matches(text, $@"(?<![\w{{|}}])(?:{words})(?![\w{{|}}])", RegexOptions.IgnoreCase).Count;
            return Words(@"und|der|die|das|ist|nicht|mit|ein|eine|f}r|f]r|von|zu|auf|den|im|}ber")
                 > Words(@"og|er|det|ikke|p}|jeg|til|som|av|med|et|vi|n}r|ogs}|v{re|i");
        }

        /// <summary>Gjør om [ \ ] { | } til ÆØÅæøå. Lengden på teksten endres ikke.</summary>
        public static string FromNorwegianCodes(string text) =>
            string.Concat(text.Select(c => Codes.IndexOf(c) is var i and >= 0 ? Letters[i] : c));

        /// <summary>Om teksten har tegn midt i ord som tyder på norske taster, for eksempel "p@" eller "h:rt".</summary>
        public static bool LooksNorwegian(string text) =>
            Regex.Matches(text, @"\p{Ll}[:;]\p{Ll}|(?<![\w.])\p{L}{0,3}@(?!\w)").Count >= 3;

        /// <summary>Setter bare inn æøå, for tekst som er lest rett fra en GEOS-fil. Lengden på teksten endres ikke.</summary>
        public static string InsertLetters(string text)
        {
            // E-postadresser beholder @
            text = Regex.Replace(text, @"@(?!(?<=\b[\w.\-]+@)[\w\-]+\.(?:no|com|net|org|se|dk)\b)", "å");

            text = Regex.Replace(text, @"(?<=\p{Lu}):(?=\p{Lu})", "Ø");
            text = Regex.Replace(text, @"(?<=\p{Lu});(?=\p{Lu})", "Æ");
            text = Regex.Replace(text, @":(?=\p{Ll})", "ø");
            text = Regex.Replace(text, @";(?=\p{Ll})", "æ");
            text = Regex.Replace(text, $@"\b({WordsEndingInOe}):(?!\w)", "$1ø", RegexOptions.IgnoreCase);

            // [ og ] er : og ; med shift
            text = Regex.Replace(text, @"\[(?=\p{Ll})", "Ø").Replace('[', ':');
            text = Regex.Replace(text, @"\](?=\p{Ll})", "Æ").Replace(']', ';');

            // Stor bokstav først i en setning
            return Regex.Replace(text, @"(?<=(?:^|[.!?]""?)\s*""?)[åøæ]", m => m.Value.ToUpperInvariant());
        }
    }
}
