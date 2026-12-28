using Kolibri.net.C64Sorter.Entities;
using System.Reflection;
using System.Xml.Linq;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>
    /// Leser og skriver Resources\links.rss, som er innholdet i Links-vinduet.
    /// </summary>
    public static class LinksFile
    {
        // Full sti settes én gang, fordi filvelgere kan endre gjeldende mappe mens programmet kjører
        public static readonly string FilePath = Path.Combine(UltmateEliteClient.ResourcesPath.FullName, "links.rss");

        /// <summary>
        /// Oppretter links.rss fra kopien som er bygget inn i programmet, dersom filen ikke finnes.
        /// </summary>
        public static void EnsureExists()
        {
            if (File.Exists(FilePath))
                return;

            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            using Stream source = Assembly.GetExecutingAssembly().GetManifestResourceStream("links.rss")
                ?? throw new FileNotFoundException("The embedded links.rss was not found.");
            using FileStream target = File.Create(FilePath);
            source.CopyTo(target);
        }

        public static List<LinkItemDetail> Load()
        {
            return GetChannel(XDocument.Load(FilePath)).Elements("item").Select(e => new LinkItemDetail
            {
                Title = ((string?)e.Element("title") ?? "").Trim(),
                Description = ((string?)e.Element("description") ?? "").Trim(),
                Link = ((string?)e.Element("link") ?? "").Trim(),
                Source = e
            }).ToList();
        }

        /// <summary>
        /// Erstatter lenkene i filen. Kanalinformasjon, datoer og andre felter beholdes.
        /// </summary>
        public static void Save(IEnumerable<LinkItemDetail> items)
        {
            XDocument doc = XDocument.Load(FilePath);
            XElement channel = GetChannel(doc);
            channel.Elements("item").Remove();

            foreach (var item in items)
            {
                XElement element = item.Source != null
                    ? new XElement(item.Source)
                    : new XElement("item",
                        new XElement("title"),
                        new XElement("link"),
                        new XElement("description"),
                        new XElement("pubDate", DateTime.UtcNow.ToString("R")),
                        new XElement("guid", new XAttribute("isPermaLink", "false"), Guid.NewGuid()));
                element.SetElementValue("title", item.Title);
                element.SetElementValue("link", item.Link);
                element.SetElementValue("description", item.Description);
                channel.Add(element);
            }

            // Skriver til en midlertidig fil først, slik at en feil underveis ikke ødelegger links.rss
            string temp = FilePath + ".tmp";
            doc.Save(temp);
            File.Move(temp, FilePath, true);
        }

        /// <summary>
        /// Sann for fullstendige http- og https-adresser
        /// </summary>
        public static bool IsValidLink(string? link)
        {
            return Uri.TryCreate(link, UriKind.Absolute, out Uri? uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        private static XElement GetChannel(XDocument doc)
        {
            return doc.Root?.Element("channel") ?? throw new InvalidDataException("The file has no RSS channel.");
        }
    }
}
