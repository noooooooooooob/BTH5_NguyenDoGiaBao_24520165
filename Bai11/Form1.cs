using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bai11
{
    public partial class Form1 : Form
    {
        private Color currentColor = Color.Black;
        private Point startPoint;
        private bool isDrawing = false;
        private Bitmap drawingBitmap;
        private Bitmap textureBitmap;
        private Graphics graphics;
        private Rectangle currentRect;

        public Form1()
        {
            InitializeComponent();
            InitializeDrawingSurface();
            InitializeTextureBitmap();
            this.DoubleBuffered = true; // Chống giật hình
        }

        private void InitializeDrawingSurface()
        {
            // Tạo bitmap để vẽ
            int drawingWidth = Math.Max(1, this.ClientSize.Width - panel1.Width);
            int drawingHeight = Math.Max(1, this.ClientSize.Height);

            drawingBitmap = new Bitmap(drawingWidth, drawingHeight);
            graphics = Graphics.FromImage(drawingBitmap);
            graphics.Clear(Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
        }

        private void InitializeTextureBitmap()
        {
            // Tạo texture bitmap cho TextureBrush
            textureBitmap = new Bitmap(100, 100); // Tăng kích thước
            using (Graphics g = Graphics.FromImage(textureBitmap))
            {
                // Tạo pattern đẹp hơn
                for (int y = 0; y < 100; y += 25)
                {
                    for (int x = 0; x < 100; x += 25)
                    {
                        if ((x / 25 + y / 25) % 2 == 0)
                        {
                            g.FillRectangle(Brushes.LightBlue, x, y, 25, 25);
                        }
                        else
                        {
                            g.FillRectangle(Brushes.LightCoral, x, y, 25, 25);
                        }
                    }
                }
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && e.X > panel1.Width)
            {
                startPoint = e.Location;
                isDrawing = true;
                currentRect = new Rectangle(startPoint.X, startPoint.Y, 0, 0);
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing || e.X <= panel1.Width) return;

            // Cập nhật hình chữ nhật hiện tại
            currentRect = GetRectangle(startPoint, e.Location);

            // Vẽ lại form để hiển thị preview
            this.Invalidate();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing || e.X <= panel1.Width) return;

            isDrawing = false;

            // Vẽ hình thật vào bitmap
            DrawShape(e.Location);

            // Vẽ lại form
            this.Invalidate();
        }

        private void DrawShape(Point endPoint)
        {
            // Tính toán hình chữ nhật (điều chỉnh tọa độ cho bitmap)
            Rectangle rect = GetRectangle(startPoint, endPoint);
            rect.X -= panel1.Width; // Điều chỉnh tọa độ X cho bitmap

            if (rect.Width <= 0 || rect.Height <= 0) return; // Bỏ qua nếu kích thước không hợp lệ

            if (rdbLine.Checked)
            {
                using (Pen pen = CreatePen())
                {
                    // Vẽ Line vào bitmap (điều chỉnh tọa độ)
                    Point bitmapStart = new Point(startPoint.X - panel1.Width, startPoint.Y);
                    Point bitmapEnd = new Point(endPoint.X - panel1.Width, endPoint.Y);
                    graphics.DrawLine(pen, bitmapStart, bitmapEnd);
                }
            }
            else if (rdbRectangle.Checked)
            {
                // XỬ LÝ RIÊNG CHO LinearGradientBrush
                if (rdbLinearGradientBrush.Checked)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        rect,
                        Color.Red,
                        currentColor,
                        LinearGradientMode.Vertical))
                    {
                        graphics.FillRectangle(brush, rect);
                    }
                }
                else
                {
                    using (Brush brush = CreateBrush())
                    {
                        graphics.FillRectangle(brush, rect);
                    }
                }
            }
            else if (rdbEllipse.Checked)
            {
                // XỬ LÝ RIÊNG CHO LinearGradientBrush
                if (rdbLinearGradientBrush.Checked)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        rect,
                        Color.Red,
                        currentColor,
                        LinearGradientMode.Vertical))
                    {
                        graphics.FillEllipse(brush, rect);
                    }
                }
                else
                {
                    using (Brush brush = CreateBrush())
                    {
                        graphics.FillEllipse(brush, rect);
                    }
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Vẽ bitmap đã vẽ
            if (drawingBitmap != null)
            {
                g.DrawImage(drawingBitmap, panel1.Width, 0);
            }

            // Nếu đang vẽ, hiển thị preview
            if (isDrawing)
            {
                Rectangle rect = currentRect;

                if (rdbLine.Checked)
                {
                    using (Pen pen = CreatePen())
                    {
                        // Vẽ preview Line (không điều chỉnh tọa độ)
                        g.DrawLine(pen, startPoint, new Point(rect.Right, rect.Bottom));
                    }
                }
                else if (rdbRectangle.Checked || rdbEllipse.Checked)
                {
                    using (Pen pen = new Pen(Color.Gray, 1) { DashStyle = DashStyle.Dash })
                    {
                        if (rdbRectangle.Checked)
                            g.DrawRectangle(pen, rect);
                        else
                            g.DrawEllipse(pen, rect);
                    }
                }
            }
        }

        private Rectangle GetRectangle(Point start, Point end)
        {
            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);
            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);

            return new Rectangle(x, y, width, height);
        }

        private Pen CreatePen()
        {
            float width = 1;
            if (float.TryParse(txtWidth.Text, out float w) && w > 0)
            {
                width = w;
            }

            return new Pen(currentColor, width);
        }

        private Brush CreateBrush()
        {
            if (rdbSolidBrush.Checked)
            {
                return new SolidBrush(currentColor);
            }
            else if (rdbHatchBrush.Checked)
            {
                return new HatchBrush(HatchStyle.Horizontal, Color.Blue, currentColor);
            }
            else if (rdbTextureBrush.Checked)
            {
                // THÊM WrapMode cho TextureBrush
                TextureBrush brush = new TextureBrush(textureBitmap);
                brush.WrapMode = WrapMode.Tile;
                return brush;
            }
            else if (rdbLinearGradientBrush.Checked)
            {
                // Phần này không dùng nữa (xử lý trong DrawShape)
                // Nhưng vẫn giữ để tránh lỗi
                return new LinearGradientBrush(
                    new Rectangle(0, 0, 100, 100),
                    Color.Red,
                    currentColor,
                    LinearGradientMode.Vertical
                );
            }

            return Brushes.Black;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = currentColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    currentColor = colorDialog.Color;
                }
            }
        }


    }
}