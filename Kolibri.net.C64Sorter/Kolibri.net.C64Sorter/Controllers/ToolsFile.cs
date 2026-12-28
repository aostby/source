using Kolibri.net.C64Sorter.Entities;
using Newtonsoft.Json;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>
    /// Leser og skriver Resources\tools.json, som er innholdet i Tools-menyen.
    /// </summary>
    public static class ToolsFile
    {
        // Full sti settes én gang, fordi filvelgere kan endre gjeldende mappe mens programmet kjører
        public static readonly string FilePath = Path.Combine(UltmateEliteClient.ResourcesPath.FullName, "tools.json");

        // System.Text.Json brukes ved skriving, fordi FileItemDetail.Icon er merket med dens JsonIgnore
        private static readonly JsonSerializerOptions _writeOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>
        /// Oppretter tools.json med FileZilla dersom filen ikke finnes.
        /// </summary>
        public static void EnsureExists()
        {
            if (File.Exists(FilePath))
                return;

            Save(new List<FileItemDetail>
            {
                new FileItemDetail
                {
                    Name = "FileZilla",
                    Description = "The FileZilla Client not only supports FTP, but also FTP over TLS (FTPS) and SFTP. It is open source software distributed free of charge under the terms of the GNU General Public License.",
                    FullPath = @"C:\Program Files\FileZilla FTP Client\filezilla.exe"
                }
            });
        }

        public static List<FileItemDetail> Load()
        {
            return JsonConvert.DeserializeObject<List<FileItemDetail>>(File.ReadAllText(FilePath)) ?? new List<FileItemDetail>();
        }

        public static void Save(IEnumerable<FileItemDetail> items)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

            // Skriver til en midlertidig fil først, slik at en feil underveis ikke ødelegger tools.json
            string temp = FilePath + ".tmp";
            File.WriteAllText(temp, System.Text.Json.JsonSerializer.Serialize(items.ToList(), _writeOptions));
            File.Move(temp, FilePath, true);
        }
    }
}
