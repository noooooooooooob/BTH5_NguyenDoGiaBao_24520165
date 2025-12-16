namespace Bai04
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            cmbFont = new ComboBox();
            chkBold = new CheckBox();
            chkItalic = new CheckBox();
            chkUnderline = new CheckBox();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            grbAlignText = new GroupBox();
            rdbRight = new RadioButton();
            rdbCenter = new RadioButton();
            rdbLeft = new RadioButton();
            label2 = new Label();
            label3 = new Label();
            cmbSize = new ComboBox();
            btnColor = new Button();
            rtbWrite = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            grbAlignText.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(27, 31);
            label1.Name = "label1";
            label1.Size = new Size(72, 38);
            label1.TabIndex = 0;
            label1.Text = "Font";
            // 
            // cmbFont
            // 
            cmbFont.FormattingEnabled = true;
            cmbFont.Location = new Point(105, 31);
            cmbFont.Name = "cmbFont";
            cmbFont.Size = new Size(182, 33);
            cmbFont.TabIndex = 1;
            cmbFont.Text = "Arial";
            cmbFont.SelectedIndexChanged += cmbFont_SelectedIndexChanged;
            // 
            // chkBold
            // 
            chkBold.AutoSize = true;
            chkBold.ImageAlign = ContentAlignment.MiddleRight;
            chkBold.Location = new Point(27, 114);
            chkBold.Name = "chkBold";
            chkBold.Size = new Size(22, 21);
            chkBold.TabIndex = 2;
            chkBold.UseVisualStyleBackColor = true;
            chkBold.CheckedChanged += CheckChange_CheckedChanged;
            // 
            // chkItalic
            // 
            chkItalic.AutoSize = true;
            chkItalic.ImageAlign = ContentAlignment.MiddleRight;
            chkItalic.Location = new Point(105, 114);
            chkItalic.Name = "chkItalic";
            chkItalic.Size = new Size(22, 21);
            chkItalic.TabIndex = 3;
            chkItalic.UseVisualStyleBackColor = true;
            chkItalic.CheckedChanged += CheckChange_CheckedChanged;
            // 
            // chkUnderline
            // 
            chkUnderline.AutoSize = true;
            chkUnderline.ImageAlign = ContentAlignment.MiddleRight;
            chkUnderline.Location = new Point(181, 114);
            chkUnderline.Name = "chkUnderline";
            chkUnderline.Size = new Size(22, 21);
            chkUnderline.TabIndex = 4;
            chkUnderline.UseVisualStyleBackColor = true;
            chkUnderline.CheckedChanged += CheckChange_CheckedChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Image = Properties.Resources.bold;
            pictureBox1.Location = new Point(55, 114);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(27, 30);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.italic;
            pictureBox2.Location = new Point(133, 114);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(27, 30);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.underline;
            pictureBox3.Location = new Point(209, 114);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(27, 30);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // grbAlignText
            // 
            grbAlignText.Controls.Add(rdbRight);
            grbAlignText.Controls.Add(rdbCenter);
            grbAlignText.Controls.Add(rdbLeft);
            grbAlignText.Location = new Point(12, 150);
            grbAlignText.Name = "grbAlignText";
            grbAlignText.Size = new Size(300, 288);
            grbAlignText.TabIndex = 8;
            grbAlignText.TabStop = false;
            grbAlignText.Text = "Align Text";
            // 
            // rdbRight
            // 
            rdbRight.AutoSize = true;
            rdbRight.Location = new Point(15, 156);
            rdbRight.Name = "rdbRight";
            rdbRight.Size = new Size(79, 29);
            rdbRight.TabIndex = 2;
            rdbRight.Text = "Right";
            rdbRight.UseVisualStyleBackColor = true;
            rdbRight.CheckedChanged += CheckChange_CheckedChanged;
            // 
            // rdbCenter
            // 
            rdbCenter.AutoSize = true;
            rdbCenter.Checked = true;
            rdbCenter.Location = new Point(15, 105);
            rdbCenter.Name = "rdbCenter";
            rdbCenter.Size = new Size(88, 29);
            rdbCenter.TabIndex = 1;
            rdbCenter.TabStop = true;
            rdbCenter.Text = "Center";
            rdbCenter.UseVisualStyleBackColor = true;
            rdbCenter.CheckedChanged += CheckChange_CheckedChanged;
            // 
            // rdbLeft
            // 
            rdbLeft.AutoSize = true;
            rdbLeft.Location = new Point(15, 53);
            rdbLeft.Name = "rdbLeft";
            rdbLeft.Size = new Size(66, 29);
            rdbLeft.TabIndex = 0;
            rdbLeft.Text = "Left";
            rdbLeft.UseVisualStyleBackColor = true;
            rdbLeft.CheckedChanged += CheckChange_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(424, 31);
            label2.Name = "label2";
            label2.Size = new Size(67, 38);
            label2.TabIndex = 9;
            label2.Text = "Size";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(408, 100);
            label3.Name = "label3";
            label3.Size = new Size(83, 38);
            label3.TabIndex = 10;
            label3.Text = "Color";
            // 
            // cmbSize
            // 
            cmbSize.FormattingEnabled = true;
            cmbSize.Location = new Point(508, 39);
            cmbSize.Name = "cmbSize";
            cmbSize.Size = new Size(182, 33);
            cmbSize.TabIndex = 11;
            cmbSize.Text = "28";
            cmbSize.SelectedIndexChanged += cmbSize_SelectedIndexChanged;
            // 
            // btnColor
            // 
            btnColor.BackColor = Color.FromArgb(255, 192, 255);
            btnColor.Location = new Point(508, 101);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(64, 34);
            btnColor.TabIndex = 12;
            btnColor.UseVisualStyleBackColor = false;
            btnColor.Click += btnColor_Click;
            // 
            // rtbWrite
            // 
            rtbWrite.Location = new Point(401, 286);
            rtbWrite.Name = "rtbWrite";
            rtbWrite.Size = new Size(314, 96);
            rtbWrite.TabIndex = 13;
            rtbWrite.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rtbWrite);
            Controls.Add(btnColor);
            Controls.Add(cmbSize);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(grbAlignText);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(chkUnderline);
            Controls.Add(chkItalic);
            Controls.Add(chkBold);
            Controls.Add(cmbFont);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            grbAlignText.ResumeLayout(false);
            grbAlignText.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbFont;
        private CheckBox chkBold;
        private CheckBox chkItalic;
        private CheckBox chkUnderline;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private GroupBox grbAlignText;
        private RadioButton rdbRight;
        private RadioButton rdbCenter;
        private RadioButton rdbLeft;
        private Label label2;
        private Label label3;
        private ComboBox cmbSize;
        private Button btnColor;
        private RichTextBox rtbWrite;
    }
}
