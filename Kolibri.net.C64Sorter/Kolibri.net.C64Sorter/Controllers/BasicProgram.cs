using System.Text;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>
    /// Gjør et BASIC V2-program om til en PRG-fil, slik at det kan sendes i én operasjon i stedet for å tastes inn.
    /// </summary>
    public static class BasicProgram
    {
        private const int LoadAddress = 0x0801;

        // Samme rekkefølge som i BASIC-ROM-en; første ord har token $80
        private static readonly string[] Keywords = (
            "END FOR NEXT DATA INPUT# INPUT DIM READ LET GOTO RUN IF RESTORE GOSUB RETURN REM STOP ON WAIT LOAD SAVE VERIFY DEF POKE PRINT# PRINT CONT LIST CLR CMD SYS OPEN CLOSE GET NEW " +
            "TAB( TO FN SPC( THEN NOT STEP + - * / ^ AND OR > = < SGN INT ABS USR FRE POS SQR RND LOG EXP COS SIN TAN ATN PEEK LEN STR$ VAL ASC CHR$ LEFT$ RIGHT$ MID$ GO").Split(' ');

        /// <summary>
        /// Lager en PRG når scriptet starter med NEW, slutter med RUN og bare har nummererte linjer mellom.
        /// Andre scripts gir false og må tastes inn.
        /// </summary>
        public static bool TryCreatePrg(string script, out byte[] prg)
        {
            prg = Array.Empty<byte>();
            var lines = script.Split('\n').Select(l => l.Trim().ToUpperInvariant()).Where(l => l.Length > 0).ToList();
            if (lines.Count < 3 || lines[0] != "NEW" || lines[^1] != "RUN")
                return false;

            // Sortert på linjenummer. Like numre: den siste gjelder, som på C64
            var program = new SortedDictionary<int, byte[]>();
            foreach (string line in lines.Skip(1).Take(lines.Count - 2))
            {
                int digits = line.TakeWhile(char.IsAsciiDigit).Count();
                if (digits == 0 || !int.TryParse(line.AsSpan(0, digits), out int number) || number > 63999)
                    return false;
                string text = line.Substring(digits).TrimStart();
                // Tegnene fra mellomrom til _ er like i ASCII og PETSCII
                if (text.Length == 0 || text.Any(c => c < ' ' || c > '_'))
                    return false;
                program[number] = Tokenize(text);
            }

            var result = new List<byte> { LoadAddress & 0xFF, LoadAddress >> 8 };
            int address = LoadAddress;
            foreach (var (number, text) in program)
            {
                address += text.Length + 5;
                if (address > 0x9FFD)
                    return false;
                result.AddRange(new[] { (byte)address, (byte)(address >> 8), (byte)number, (byte)(number >> 8) });
                result.AddRange(text);
                result.Add(0);
            }
            result.AddRange(new byte[] { 0, 0 });
            prg = result.ToArray();
            return true;
        }

        private static byte[] Tokenize(string text)
        {
            var result = new List<byte>();
            bool quoted = false, data = false;
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (c == '"')
                    quoted = !quoted;
                else if (c == ':' && !quoted)
                    data = false;

                if (!quoted && !data && c != '"' && c != ' ')
                {
                    int token = c == '?' ? Array.IndexOf(Keywords, "PRINT")
                        : Array.FindIndex(Keywords, k => string.CompareOrdinal(text, i, k, 0, k.Length) == 0);
                    if (token >= 0)
                    {
                        result.Add((byte)(0x80 + token));
                        i += c == '?' ? 1 : Keywords[token].Length;
                        if (Keywords[token] == "REM")
                        {
                            result.AddRange(Encoding.ASCII.GetBytes(text.Substring(i)));
                            break;
                        }
                        data = Keywords[token] == "DATA";
                        continue;
                    }
                }
                result.Add((byte)c);
                i++;
            }
            return result.ToArray();
        }
    }
}
