namespace Bai06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rtbWrite.Clear();

            foreach (FontFamily font in FontFamily.Families)
            {
                 // Thử tạo font với size 10
                 Font currentFont = new Font(font, 10);

                 // Thêm tên font với chính font đó
                 rtbWrite.SelectionFont = currentFont;



                 rtbWrite.AppendText(font.Name + "\n");
                //nếu mà dùng rtbWrite.text += font.Name + "\n"; thì sẽ thêm bằng font mặc định

            }
        }
    }
}
