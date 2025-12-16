using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Bai10
{
    public partial class Form1 : Form
    {


        private List<Point> points = new List<Point>(); // Lưu các điểm đã click




        private Pen currentPen; // Pen hiện tại






        public Form1()
        {
            InitializeComponent();
            InitializePen(); // Khởi tạo Pen ban đầu
            this.DoubleBuffered = true; // Chống giật hình
        }

        private void InitializePen()
        {
            // Tạo Pen với các thông số mặc định từ ComboBox
            currentPen = CreatePenFromControls();
        }

        private Pen CreatePenFromControls()
        {
            // Lấy giá trị width từ ComboBox2
            float width = 8;
            if (float.TryParse(comboBox2.SelectedItem?.ToString(), out float w))
            {
                width = w;
            }

            // Màu sắc mặc định
            Color penColor = Color.Blue;

            // Tạo Pen
            Pen pen = new Pen(penColor, width);

            // Lấy DashStyle
            string dashStyle = cmbDashStyle.SelectedItem?.ToString() ?? "Solid";
            pen.DashStyle = GetDashStyle(dashStyle);

            // Lấy LineJoin
            string lineJoin = comboBox3.SelectedItem?.ToString() ?? "Miter";
            pen.LineJoin = GetLineJoin(lineJoin);

            // Lấy DashCap
            string dashCap = comboBox4.SelectedItem?.ToString() ?? "Flat";
            pen.DashCap = GetDashCap(dashCap);

            // Lấy StartCap
            string startCap = comboBox5.SelectedItem?.ToString() ?? "Flat";
            pen.StartCap = GetLineCap(startCap);

            // Lấy EndCap
            string endCap = comboBox6.SelectedItem?.ToString() ?? "Flat";
            pen.EndCap = GetLineCap(endCap);

            return pen;
        }

        // Các hàm chuyển đổi từ string sang enum
        private DashStyle GetDashStyle(string style)
        {
            switch (style)
            {
                case "Solid": return DashStyle.Solid;
                case "Dash": return DashStyle.Dash;
                case "Dot": return DashStyle.Dot;
                case "DashDot": return DashStyle.DashDot;
                case "DashDotDot": return DashStyle.DashDotDot;
                default: return DashStyle.Solid;
            }
        }

        private LineJoin GetLineJoin(string join)
        {
            switch (join)
            {
                case "Miter": return LineJoin.Miter;
                case "Bevel": return LineJoin.Bevel;
                case "Round": return LineJoin.Round;
                case "MiterClipped": return LineJoin.MiterClipped;
                default: return LineJoin.Miter;
            }
        }

        private DashCap GetDashCap(string cap)
        {
            switch (cap)
            {
                case "Flat": return DashCap.Flat;
                case "Round": return DashCap.Round;
                case "Triangle": return DashCap.Triangle;
                default: return DashCap.Flat;
            }
        }

        private LineCap GetLineCap(string cap)
        {
            switch (cap)
            {
                case "Flat": return LineCap.Flat;
                case "Square": return LineCap.Square;
                case "Round": return LineCap.Round;
                case "Triangle": return LineCap.Triangle;
                case "NoAnchor": return LineCap.NoAnchor;
                case "SquareAnchor": return LineCap.SquareAnchor;
                case "RoundAnchor": return LineCap.RoundAnchor;
                case "DiamondAnchor": return LineCap.DiamondAnchor;
                case "ArrowAnchor": return LineCap.ArrowAnchor;
                default: return LineCap.Flat;
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Thêm điểm vào danh sách
                points.Add(e.Location);

                // Cập nhật Pen với thông số mới từ ComboBox
                if (currentPen != null)
                    currentPen.Dispose(); // Giải phóng Pen cũ Dispose làm quan trọng để tránh rò rỉ bộ nhớ

                currentPen = CreatePenFromControls();

                // Vẽ lại form
                this.Invalidate();
            }
            else if (e.Button == MouseButtons.Right)
            {
                // Xóa tất cả các điểm (reset)
                points.Clear();
                this.Invalidate();
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; // Làm mịn

            // Vẽ tất cả các đường nối giữa các điểm
            if (points.Count > 1)
            {
                for (int i = 0; i < points.Count - 1; i++)
                {
                    g.DrawLine(currentPen, points[i], points[i + 1]);
                }
            }

            // Vẽ các điểm đã click (để dễ nhìn)
            foreach (Point point in points)
            {
                g.FillEllipse(Brushes.Red, point.X - 3, point.Y - 3, 6, 6);
            }
        }

        // Sự kiện khi thay đổi ComboBox
        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Cập nhật Pen khi thay đổi thuộc tính
            if (currentPen != null)
                currentPen.Dispose();

            currentPen = CreatePenFromControls();
            this.Invalidate();
        }




    }
}