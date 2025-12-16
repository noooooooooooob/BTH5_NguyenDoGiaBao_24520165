using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai08
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // chống giật hình
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            panel1.Invalidate();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = panel1.Width;
            int h = panel1.Height;

            int cx = w / 2;
            int cy = h / 2;

            int radius = Math.Min(w, h) / 2 - 20;

            // vẽ hình tròn
            g.DrawEllipse(new Pen(Color.Black, 4),
                cx - radius, cy - radius,
                radius * 2, radius * 2);

            // === 60 dấu chấm phút ===
            for (int i = 0; i < 60; i++)
            {
                double angle = i * 6 * Math.PI / 180;

                int x = (int)(cx + Math.Cos(angle) * (radius - 10));
                int y = (int)(cy + Math.Sin(angle) * (radius - 10));

                if (i % 5 != 0) // bỏ các vạch lớn 12 giờ
                {
                    g.FillEllipse(Brushes.Gray, x - 2, y - 2, 4, 4);
                }
            }

            // === 12 vạch giờ ===
            for (int i = 0; i < 12; i++)
            {
                double angle = i * 30 * Math.PI / 180;

                int x1 = (int)(cx + Math.Cos(angle) * (radius - 10));
                int y1 = (int)(cy + Math.Sin(angle) * (radius - 10));

                int x2 = (int)(cx + Math.Cos(angle) * (radius - 25));
                int y2 = (int)(cy + Math.Sin(angle) * (radius - 25));

                g.DrawLine(new Pen(Color.White, 4), x1, y1, x2, y2);
            }

            DateTime now = DateTime.Now;

            // === Kim giờ ===
            double hourAngle = (now.Hour % 12 + now.Minute / 60.0) * 30;
            DrawDiamondHand(g, cx, cy, hourAngle, radius * 0.5, 6, Color.DarkBlue);

            // === Kim phút ===
            double minuteAngle = (now.Minute + now.Second / 60.0) * 6;
            DrawDiamondHand(g, cx, cy, minuteAngle, radius * 0.75, 4, Color.Green);

            // === Kim giây ===
            double secondAngle = now.Second * 6;
            DrawDiamondHand(g, cx, cy, secondAngle, radius * 0.85, 2, Color.Red);

            // điểm tâm
            g.FillEllipse(Brushes.Black, cx - 8, cy - 8, 16, 16);
        }


        private void DrawDiamondHand(Graphics g, int cx, int cy, double angleDeg, double length, double halfWidth, Color color)
        {
            double angle = (angleDeg - 90) * Math.PI / 180;

            // hướng kim
            double dx = Math.Cos(angle);
            double dy = Math.Sin(angle);

            // hướng vuông góc
            double px = -dy;
            double py = dx;

            // 4 điểm của hình thoi
            PointF p1 = new PointF(cx + (float)(dx * length), cy + (float)(dy * length));           // đỉnh đầu
            PointF p2 = new PointF(cx + (float)(px * halfWidth), cy + (float)(py * halfWidth));     // trái
            PointF p3 = new PointF(cx - (float)(dx * length * 0.2), cy - (float)(dy * length * 0.2)); // đỉnh đuôi
            PointF p4 = new PointF(cx - (float)(px * halfWidth), cy - (float)(py * halfWidth));     // phải

            PointF[] pts = { p1, p2, p3, p4 };

            g.FillPolygon(new SolidBrush(color), pts);
        }

    }
}
