namespace Bai04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void ReloadFont()
        {
            //Kiem tra neu cac control chua san sang thi thoat
            //nếu ko có cái này sẽ bị lỗi null reference exception
            if (cmbFont == null || cmbFont.SelectedItem == null ||
                cmbSize == null || cmbSize.SelectedItem == null ||
                chkBold == null || chkItalic == null || chkUnderline == null ||
                btnColor == null || rtbWrite == null)
            {
                return; // Thoát nếu có control nào đó chưa sẵn sàng
            }









            FontStyle style = FontStyle.Regular;
            if (chkBold.Checked)
            {
                style |= FontStyle.Bold;
            }
            if (chkItalic.Checked)
            {
                style |= FontStyle.Italic;
            }
            if (chkUnderline.Checked)
            {
                style |= FontStyle.Underline;
            }
            string fontName = cmbFont.SelectedItem.ToString();
            int fontSize = int.Parse(cmbSize.SelectedItem.ToString());


            //Tao font moi va gan cho RichTextBox từ những gia tri tren
            Font font = new Font(fontName, fontSize, style);
            rtbWrite.Font = font;



            //Gan mau chu cho RichTextBox
            Color color = btnColor.BackColor;
            rtbWrite.ForeColor = color;




            //Gan canh le cho RichTextBox
            if (rdbLeft.Checked)
            {
                rtbWrite.SelectionAlignment = HorizontalAlignment.Left;
            }
            else if (rdbCenter.Checked)
            {
                rtbWrite.SelectionAlignment = HorizontalAlignment.Center;
            }
            else if (rdbRight.Checked)
            {
                rtbWrite.SelectionAlignment = HorizontalAlignment.Right;
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (var font in System.Drawing.FontFamily.Families)
            {
                cmbFont.Items.Add(font.Name);
            }
            cmbFont.SelectedItem = "Arial";



            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20,
                    22, 24, 26, 28, 36, 48, 72
            };
            foreach (int s in sizes)
            {
                cmbSize.Items.Add(s);
            }
            cmbSize.SelectedItem = 28;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                btnColor.BackColor = cd.Color;
                ReloadFont();
            }
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadFont();
        }

        private void cmbFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadFont();
        }



        private void CheckChange_CheckedChanged(object sender, EventArgs e)
        {
            ReloadFont();
        }
    }
}
