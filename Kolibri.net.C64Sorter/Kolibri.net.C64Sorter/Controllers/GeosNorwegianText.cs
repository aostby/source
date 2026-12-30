using System.Text.RegularExpressions;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>
    /// Gjør om tekst skrevet med engelsk tegnsett i GEOS til norsk.
    /// De norske tastene gir @ (å), : (ø) og ; (æ). Kolon og semikolon som skilletegn beholdes.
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
