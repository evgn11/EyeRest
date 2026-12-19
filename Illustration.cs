using System.Drawing;
using System.Drawing.Drawing2D;

namespace EyeRest
{
    static class Illustration
    {
        static void Shape(Graphics g, int rgb, params int[] xy)
        {
            Point[] p = new Point[xy.Length / 2];
            for (int i = 0; i < p.Length; ++i)
                p[i] = new Point(xy[i * 2], xy[i * 2 + 1]);
            using (var brush = new SolidBrush(Color.FromArgb(rgb >> 16, (rgb >> 8) & 255, rgb & 255)))
                g.FillPolygon(brush, p);
        }

        static void Pine(Graphics g, int x, int y, int h)
        {
            for (int i = 0; i < 4; i++)
            {
                int top = y - h + i * h / 5;
                int r = (5 + 2 * i) * h / 60;
                Shape(g, 0x104952, x, top, x-r, top+h*2/5, x+r, top+h*2/5);
            }
        }

        public static void Draw(Graphics g, Rectangle bounds)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            GraphicsState state = g.Save();
            try
            {
                g.SetClip(bounds, CombineMode.Intersect);
                g.TranslateTransform(bounds.X, bounds.Y);
                g.ScaleTransform(bounds.Width / 560f, bounds.Height / 145f);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var sky = new LinearGradientBrush(new Point(0,-1), new Point(0,100),
                    Color.FromArgb(116,212,211), Color.FromArgb(255,240,199)))
                    g.FillRectangle(sky, 0, 0, 560, 99);
                using (var sun = new SolidBrush(Color.FromArgb(255,249,201)))
                    g.FillEllipse(sun, 306, 22, 52, 52);

                Shape(g, 0x79BBB7, 0,68, 79,30, 130,53, 189,14, 232,47, 247,39,
                    311,77, 355,54, 375,61, 436,24, 560,79, 560,101, 0,101);
                Shape(g, 0xE4F8E9, 150,40, 189,14, 218,36, 190,26, 184,32, 177,29);
                Shape(g, 0xE4F8E9, 408,41, 436,24, 469,39, 438,33, 428,37, 426,34);
                Shape(g, 0x469A9B, 0,35, 55,55, 86,48, 141,74, 172,63, 268,93,
                    310,88, 387,66, 411,72, 507,37, 560,59, 560,99, 0,99);
                using (var lake = new LinearGradientBrush(new Point(0,95), new Point(0,146),
                    Color.FromArgb(164,230,210), Color.FromArgb(48,165,175)))
                    g.FillRectangle(lake, 0, 96, 560, 50);
                using (var light = new Pen(Color.FromArgb(180,255,249,201), 2))
                {
                    g.DrawLine(light, 308,100, 356,100);
                    g.DrawLine(light, 321,105, 366,105);
                    g.DrawLine(light, 299,111, 340,111);
                    g.DrawLine(light, 324,119, 352,119);
                    g.DrawLine(light, 295,130, 317,130);
                }
                Shape(g, 0x21777D, 0,55, 82,76, 123,91, 230,99, 0,103);
                Shape(g, 0x21777D, 560,59, 484,85, 391,98, 560,101);
                Shape(g, 0x104952, 0,85, 63,107, 139,122, 175,136, 254,145, 0,145);
                Shape(g, 0x104952, 560,90, 519,114, 463,124, 397,145, 560,145);
                Pine(g, 9,99,86);
                Pine(g, 38,103,57);
                Pine(g, 63,113,78);
                Pine(g, 85,117,42);
                Pine(g, 118,125,32);
                Pine(g, 478,125,40);
                Pine(g, 502,121,63);
                Pine(g, 526,116,42);
                Pine(g, 547,105,87);
            }
            finally { g.Restore(state); }
        }
    }
}
