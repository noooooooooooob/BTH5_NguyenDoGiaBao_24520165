namespace Bai09
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Red, 2);
            Brush brush = new SolidBrush(Color.Red);



            //Draw (pen, vị trí X, vị trí Y, chiều rộng, chiều cao)
            //Fill (Brushes, vị trí X, vị trí Y, chiều rộng, chiều cao)
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    // Vẽ hình tròn
                    g.DrawEllipse(pen, 200, 200, 200, 200);
                    break;
                case 1:
                    // Vẽ hình vuông
                    g.DrawRectangle(pen, 200, 200, 200, 200);
                    break;
                case 2:
                    // Vẽ hình elip
                    g.DrawEllipse(pen, 200, 200, 200, 100);
                    break;
                case 3:
                    // Vẽ hình quạt
                    g.DrawPie(pen, 200, 200, 200, 200, 0, 90);
                    break;




                case 4:
                    // Vẽ Fill hình tròn
                    g.FillEllipse(brush, 200, 200, 200, 200);
                    break;
                case 5:
                    // Vẽ Fill hình vuông
                    g.FillRectangle(brush, 200, 200, 200, 200);
                    break;
                case 6:
                    // Vẽ Fill hình elip
                    g.FillEllipse(brush, 200, 200, 200, 100);
                    break;
                case 7:
                    // Vẽ Fill hình quạt
                    g.FillPie(brush, 200, 200, 200, 200, 0, 90);
                    break;

            }
        }





    }
}
