using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>Skriftene i Resources\Fonts. Load gjør dem tilgjengelige bare for dette programmet, og Install legger dem inn i Windows.</summary>
    internal static class GeosFonts
    {
        private const uint Private = 0x10;

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode, EntryPoint = "AddFontResourceExW")]
        private static extern int AddFontResourceEx(string fileName, uint flags, IntPtr reserved);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendNotifyMessageW")]
        private static extern bool SendNotifyMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam);

        // Der Windows legger skrifter som er installert bare for én bruker. Det krever ikke administrator
        private static readonly string UserFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Fonts");
        private const string UserKey = @"Software\Microsoft\Windows NT\CurrentVersion\Fonts";

        private static readonly Lazy<int> Loaded = new(() => Files().Sum(file => AddFontResourceEx(file, Private, IntPtr.Zero)));

        private static string[] Files()
        {
            // Som én exe-fil er BaseDirectory en midlertidig mappe, mens Resources ligger ved siden av exe-filen
            var folder = new[] { Path.GetDirectoryName(Environment.ProcessPath), AppContext.BaseDirectory }
                .Where(root => root != null).Select(root => Path.Combine(root!, "Resources", "Fonts")).FirstOrDefault(Directory.Exists);
            return folder != null ? Directory.GetFiles(folder, "*.ttf", SearchOption.AllDirectories) : Array.Empty<string>();
        }

        private static readonly Lazy<HashSet<string>> Names = new(() => Files().Select(file => Path.GetFileNameWithoutExtension(file)!).ToHashSet());

        /// <summary>Om skriften følger med programmet. De fra GEOS-disker ligger ikke på GitHub.</summary>
        public static bool Has(string name) => Names.Value.Contains(name);

        /// <summary>Laster skriftene første gang, og svarer med hvor mange som ble lastet.</summary>
        public static int Load() => Loaded.Value;

        /// <summary>Installerer skriftene i Windows for denne brukeren, så Word og andre programmer finner dem. Svarer med antallet.</summary>
        public static int Install() => Install(UserFolder, UserKey);

        internal static int Install(string folder, string registryKey)
        {
            var files = Files();
            if (files.Length == 0) throw new DirectoryNotFoundException("The folder Resources\\Fonts is missing.");
            Directory.CreateDirectory(folder);
            using var key = Registry.CurrentUser.CreateSubKey(registryKey);
            foreach (string file in files)
            {
                string target = Path.Combine(folder, Path.GetFileName(file));
                // En skrift som er installert fra før er låst av Windows, og skal bare kopieres når den er endret
                if (!File.Exists(target) || !File.ReadAllBytes(target).AsSpan().SequenceEqual(File.ReadAllBytes(file)))
                    File.Copy(file, target, true);
                key.SetValue($"{Path.GetFileNameWithoutExtension(file)} (TrueType)", target);
                if (AddFontResourceEx(target, 0, IntPtr.Zero) == 0) throw new InvalidOperationException($"Windows did not accept {target}");
            }
            SendNotifyMessage(0xFFFF, 0x1D, IntPtr.Zero, IntPtr.Zero); // WM_FONTCHANGE til alle vinduer
            return files.Length;
        }
    }
}
