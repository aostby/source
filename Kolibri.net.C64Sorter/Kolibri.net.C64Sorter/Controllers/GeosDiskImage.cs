using System.Text;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>En fil i katalogen på en GEOS-disk.</summary>
    public sealed record GeosFile(string Name, string ClassName, byte GeosType, bool IsVlir, DateTime? Modified, int Track, int Sector, int InfoTrack, int InfoSector)
    {
        /// <summary>Tekstdokument fra geoWrite.</summary>
        public bool IsGeoWrite => IsVlir && ClassName.StartsWith("Write Image");
    }

    /// <summary>Leser GEOS-filer fra diskbilder (D64, D71 og D81). Skriver aldri til disken.</summary>
    public sealed class GeosDiskImage
    {
        public static readonly string[] Extensions = { ".d64", ".d71", ".d81" };

        private readonly byte[] _data;
        private readonly bool _is1581;
        private readonly int _tracks;

        public string DiskName { get; }
        public List<GeosFile> Files { get; } = new();

        public GeosDiskImage(string fileName)
        {
            _data = File.ReadAllBytes(fileName);
            // Noen diskbilder har en byte med feilinformasjon per sektor til slutt
            (_is1581, _tracks) = _data.Length switch
            {
                174848 or 175531 => (false, 35),
                196608 or 197376 => (false, 40),
                349696 or 351062 => (false, 70),
                819200 or 822400 => (true, 80),
                _ => throw new InvalidDataException($"{Path.GetFileName(fileName)} is not a D64, D71 or D81 disk image.")
            };

            var header = Sector(_is1581 ? 40 : 18, 0);
            DiskName = Name(header, _is1581 ? 4 : 0x90);
            ReadDirectory(_is1581 ? 40 : 18, _is1581 ? 3 : 1);
            // Filer som er lagt på rammen i deskTop ligger i en egen blokk
            if (Encoding.ASCII.GetString(header, 0xAD, 4) == "GEOS" && header[0xAB] != 0) ReadDirectory(header[0xAB], header[0xAC]);
        }

        private void ReadDirectory(int track, int sector)
        {
            var seen = new HashSet<(int, int)>();
            while (track != 0 && seen.Add((track, sector)))
            {
                var block = Sector(track, sector);
                for (int i = 0; i < 256; i += 32)
                {
                    if ((block[i + 2] & 0x80) == 0) continue; // Slettet eller tom plass
                    byte type = block[i + 24];
                    string className = type != 0 && block[i + 21] != 0
                        ? Text(Sector(block[i + 21], block[i + 22]), 77, 20)
                        : string.Empty;
                    Files.Add(new GeosFile(Name(block, i + 5), className, type, block[i + 23] == 1, Date(block, i + 25),
                        block[i + 3], block[i + 4], block[i + 21], block[i + 22]));
                }
                (track, sector) = (block[0], block[1]);
            }
        }

        /// <summary>Postene i en VLIR-fil. Tomme poster er null.</summary>
        public byte[]?[] ReadRecords(GeosFile file)
        {
            var index = Sector(file.Track, file.Sector);
            var records = new byte[]?[127];
            for (int i = 0; i < records.Length; i++)
                if (index[2 + 2 * i] != 0) records[i] = Chain(index[2 + 2 * i], index[3 + 2 * i]);
            return records;
        }

        private byte[] Chain(int track, int sector)
        {
            var result = new MemoryStream();
            var seen = new HashSet<(int, int)>();
            while (track != 0)
            {
                if (!seen.Add((track, sector))) throw new InvalidDataException("The file is damaged (circular sector chain).");
                var block = Sector(track, sector);
                (track, sector) = (block[0], block[1]);
                result.Write(block, 2, track != 0 ? 254 : Math.Max(0, sector - 1));
            }
            return result.ToArray();
        }

        private byte[] Sector(int track, int sector)
        {
            if (track < 1 || track > _tracks || sector >= SectorsOn(track))
                throw new InvalidDataException($"The disk image is damaged (track {track}, sector {sector}).");
            int number = sector;
            for (int t = 1; t < track; t++) number += SectorsOn(t);
            return _data.AsSpan(number * 256, 256).ToArray();
        }

        private int SectorsOn(int track)
        {
            if (_is1581) return 40;
            if (_tracks == 70 && track > 35) track -= 35; // Side to av en D71
            return track <= 17 ? 21 : track <= 24 ? 19 : track <= 30 ? 18 : 17;
        }

        private static string Name(byte[] block, int start)
        {
            int length = Array.IndexOf(block, (byte)0xA0, start, 16) is var end && end >= 0 ? end - start : 16;
            return Text(block, start, length);
        }

        private static string Text(byte[] block, int start, int length)
        {
            var text = Encoding.Latin1.GetString(block, start, length);
            int end = text.IndexOf('\0');
            return (end < 0 ? text : text[..end]).Trim();
        }

        private static DateTime? Date(byte[] block, int start)
        {
            int year = block[start] >= 80 ? 1900 + block[start] : 2000 + block[start];
            try { return new DateTime(year, block[start + 1], block[start + 2], block[start + 3], block[start + 4], 0); }
            catch (ArgumentOutOfRangeException) { return null; }
        }
    }
}
