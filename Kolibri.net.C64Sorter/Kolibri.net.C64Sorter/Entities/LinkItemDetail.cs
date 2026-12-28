using System.Xml.Linq;

namespace Kolibri.net.C64Sorter.Entities
{
    /// <summary>
    /// En lenke i links.rss
    /// </summary>
    public class LinkItemDetail
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;

        /// <summary>
        /// Det opprinnelige elementet, slik at dato og andre felter beholdes. Null for nye lenker.
        /// </summary>
        public XElement? Source { get; set; }
    }
}
