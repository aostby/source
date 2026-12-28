using System.Reflection;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>
    /// BASIC-scripts i Resources, som kan sendes til C64 fra Send Command-menyen.
    /// Filene heter Script_Gruppe_Navn.txt, der gruppen blir en undermeny.
    /// </summary>
    public static class ScriptFiles
    {
        private const string Prefix = "Script_";

        // Full sti settes én gang, fordi filvelgere kan endre gjeldende mappe mens programmet kjører
        public static readonly string FolderPath = UltmateEliteClient.ResourcesPath.FullName;

        /// <summary>
        /// Kopierer scriptene som er bygget inn i programmet til Resources. Filer som finnes fra før, røres ikke.
        /// </summary>
        public static void EnsureExists()
        {
            Directory.CreateDirectory(FolderPath);
            Assembly assembly = Assembly.GetExecutingAssembly();
            foreach (string name in assembly.GetManifestResourceNames().Where(n => n.StartsWith(Prefix)))
            {
                string path = Path.Combine(FolderPath, name);
                if (File.Exists(path))
                    continue;

                using Stream source = assembly.GetManifestResourceStream(name)!;
                using FileStream target = File.Create(path);
                source.CopyTo(target);
            }
        }

        public static List<FileInfo> GetFiles()
        {
            var folder = new DirectoryInfo(FolderPath);
            if (!folder.Exists)
                return new List<FileInfo>();
            return folder.GetFiles(Prefix + "*.txt").OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>
        /// Script_List_HideLineNumbers.txt gir gruppen "List" og navnet "Hide line numbers".
        /// Gruppen er tom når filnavnet bare har én del.
        /// </summary>
        public static (string Group, string Name) GetMenuText(FileInfo file)
        {
            string text = Path.GetFileNameWithoutExtension(file.Name).Substring(Prefix.Length);
            int split = text.IndexOf('_');
            return split > 0 && split < text.Length - 1
                ? (ToWords(text.Substring(0, split)), ToWords(text.Substring(split + 1)))
                : (string.Empty, ToWords(text));
        }

        public static string Read(FileInfo file)
        {
            // Sendingen deler på Environment.NewLine, så alle typer linjeskift gjøres like
            return string.Join(Environment.NewLine, File.ReadAllLines(file.FullName)).TrimEnd();
        }

        private static string ToWords(string text)
        {
            text = text.Replace('_', ' ').Trim();
            // Mellomrom mellom liten og stor bokstav: HideLineNumbers -> Hide line numbers
            text = System.Text.RegularExpressions.Regex.Replace(text, "(?<=[a-z])[A-Z](?=[a-z])", m => " " + m.Value.ToLowerInvariant());
            return text.Length == 0 ? "(no name)" : char.ToUpperInvariant(text[0]) + text.Substring(1);
        }
    }
}
