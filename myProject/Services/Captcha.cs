using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace myProject.Services
{
    public static class Captcha
    {
        private static string _currentCode;


        public static BitmapSource Generate(out string code)
        {
            var rnd = new Random();
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

            code = string.Empty;
            for (int i = 0; i < 5; i++)
                code += chars[rnd.Next(chars.Length)];

            _currentCode = code;
            return Render(code);
        }


        public static bool Check(string input)
        {
            return string.Equals(_currentCode, input, StringComparison.OrdinalIgnoreCase);
        }

        private static BitmapSource Render(string code)
        {
            int width = 150;
            int height = 50;
            double dpi = 96;

            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));
                var typeface = new Typeface("Segoe UI");

                var ft = new FormattedText(
                    code,
                    System.Globalization.CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight,
                    typeface,
                    32,
                    Brushes.Black,
                    dpi);

                dc.DrawText(ft, new Point(10, 5));
            }

            var bmp = new RenderTargetBitmap(width, height, dpi, dpi, PixelFormats.Pbgra32);
            bmp.Render(dv);
            return bmp;

        }
    }
};
