using System.Drawing.Printing;
using System.Runtime.InteropServices;

namespace Kolibri.net.C64Sorter.Controllers
{
    /// <summary>Skriver ut et geoWrite-dokument med topptekst, bunntekst og sideskift, med samme skrifter og bredde som i RTF-filen.</summary>
    internal sealed class GeoWritePrintDocument : PrintDocument
    {
        private const int WM_USER = 0x400, EM_EXGETSEL = WM_USER + 52, EM_FORMATRANGE = WM_USER + 57;
        private const int VerticalMargin = 1134, HeaderMargin = 720; // Twips, 1440 per tomme, som i RTF-filen

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        private struct CharRange { public int Min, Max; }

        [StructLayout(LayoutKind.Sequential)]
        private struct FormatRange { public IntPtr Hdc, HdcTarget; public Rect Area, Page; public CharRange Chars; }

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref FormatRange range);

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref CharRange range);

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        private readonly GeoWriteRtf.PrintParts _parts;
        private readonly RichTextBox _body = new(), _edge = new();
        private int _part, _next, _length, _page;

        public GeoWritePrintDocument(GeoWriteDocument document, bool norwegian)
        {
            _parts = document.ToPrint(norwegian);
            DocumentName = document.Name;
            var a4 = PrinterSettings.PaperSizes.Cast<PaperSize>().FirstOrDefault(p => p.Kind == PaperKind.A4);
            if (a4 != null) DefaultPageSettings.PaperSize = a4;
        }

        protected override void OnBeginPrint(PrintEventArgs e)
        {
            base.OnBeginPrint(e);
            _page = 0;
            LoadPart(0);
        }

        private void LoadPart(int part)
        {
            _part = part;
            _next = 0;
            _length = Load(_body, _parts.Body[part]);
        }

        /// <summary>Laster teksten, og svarer med lengden. Den teller også skjult tekst, som adressen i en lenke.</summary>
        private static int Load(RichTextBox box, string rtf)
        {
            _ = box.Handle; // Kontrollen vises aldri, så vinduet må lages her
            box.Rtf = rtf;
            box.SelectAll();
            var all = new CharRange();
            SendMessage(box.Handle, EM_EXGETSEL, IntPtr.Zero, ref all);
            return all.Max;
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            _page++;
            static int Twips(float hundredths) => (int)Math.Round(hundredths * 14.4);
            // På papir er nullpunktet hjørnet av det skriveren kan skrive på, men i forhåndsvisningen er det hjørnet av arket
            bool preview = PrintController.IsPreview;
            int offsetX = preview ? 0 : Twips(e.PageSettings.HardMarginX), offsetY = preview ? 0 : Twips(e.PageSettings.HardMarginY);
            var page = new Rect { Left = -offsetX, Top = -offsetY, Right = Twips(e.PageBounds.Width) - offsetX, Bottom = Twips(e.PageBounds.Height) - offsetY };
            int left = page.Left + Math.Max(0, (page.Right - page.Left - _parts.Width) / 2);
            Rect Area(int top, int bottom) => new() { Left = left, Top = top, Right = left + _parts.Width, Bottom = bottom };

            var hdc = e.Graphics!.GetHdc();
            try
            {
                int top = page.Top + VerticalMargin, bottom = page.Bottom - VerticalMargin;
                int middle = (page.Top + page.Bottom) / 2;
                if (_parts.Header != null)
                {
                    int length = Load(_edge, _parts.Header(_page));
                    var (_, end) = Draw(_edge, hdc, Area(page.Top + HeaderMargin, middle), page, 0, length, true);
                    top = Math.Max(top, end);
                }
                if (_parts.Footer != null)
                {
                    int length = Load(_edge, _parts.Footer(_page));
                    var (_, end) = Draw(_edge, hdc, Area(middle, page.Bottom - HeaderMargin), page, 0, length, false);
                    int start = page.Bottom - HeaderMargin - (end - middle);
                    Draw(_edge, hdc, Area(start, page.Bottom - HeaderMargin), page, 0, length, true);
                    bottom = Math.Min(bottom, start);
                }

                var (next, _) = Draw(_body, hdc, Area(top, bottom), page, _next, _length, true);
                // Det siste tegnet er linjeskiftet som alltid avslutter teksten
                bool done = next <= _next || next >= _length - 1;
                _next = next;
                e.HasMorePages = !done || _part + 1 < _parts.Body.Count;
                if (done && e.HasMorePages) LoadPart(_part + 1);
            }
            finally
            {
                e.Graphics.ReleaseHdc(hdc);
            }
        }

        /// <summary>Tegner eller bare måler teksten. Svarer med neste tegn og hvor langt ned teksten rakk.</summary>
        private static (int Next, int Bottom) Draw(RichTextBox box, IntPtr hdc, Rect area, Rect page, int from, int to, bool render)
        {
            var range = new FormatRange { Hdc = hdc, HdcTarget = hdc, Area = area, Page = page, Chars = new CharRange { Min = from, Max = to } };
            int next = (int)SendMessage(box.Handle, EM_FORMATRANGE, render ? 1 : 0, ref range);
            SendMessage(box.Handle, EM_FORMATRANGE, IntPtr.Zero, IntPtr.Zero); // Tømmer det kontrollen husker om siden
            return (next, range.Area.Bottom);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _body.Dispose();
                _edge.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
