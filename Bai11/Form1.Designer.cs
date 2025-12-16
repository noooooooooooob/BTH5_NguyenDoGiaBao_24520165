namespace Bai11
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
            panel1 = new Panel();
            grbBrushes = new GroupBox();
            rdbLinearGradientBrush = new RadioButton();
            rdbTextureBrush = new RadioButton();
            rdbHatchBrush = new RadioButton();
            rdbSolidBrush = new RadioButton();
            grbPen = new GroupBox();
            btnColor = new Button();
            txtWidth = new TextBox();
            label1 = new Label();
            grbShapes = new GroupBox();
            rdbEllipse = new RadioButton();
            rdbRectangle = new RadioButton();
            rdbLine = new RadioButton();
            panel1.SuspendLayout();
            grbBrushes.SuspendLayout();
            grbPen.SuspendLayout();
            grbShapes.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(grbBrushes);
            panel1.Controls.Add(grbPen);
            panel1.Controls.Add(grbShapes);
            panel1.Location = new Point(-2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(369, 909);
            panel1.TabIndex = 0;
            // 
            // grbBrushes
            // 
            grbBrushes.BackColor = SystemColors.ActiveBorder;
            grbBrushes.Controls.Add(rdbLinearGradientBrush);
            grbBrushes.Controls.Add(rdbTextureBrush);
            grbBrushes.Controls.Add(rdbHatchBrush);
            grbBrushes.Controls.Add(rdbSolidBrush);
            grbBrushes.Location = new Point(14, 488);
            grbBrushes.Name = "grbBrushes";
            grbBrushes.Size = new Size(320, 373);
            grbBrushes.TabIndex = 3;
            grbBrushes.TabStop = false;
            grbBrushes.Text = "Brushes";
            // 
            // rdbLinearGradientBrush
            // 
            rdbLinearGradientBrush.AutoSize = true;
            rdbLinearGradientBrush.Location = new Point(25, 303);
            rdbLinearGradientBrush.Name = "rdbLinearGradientBrush";
            rdbLinearGradientBrush.Size = new Size(194, 29);
            rdbLinearGradientBrush.TabIndex = 3;
            rdbLinearGradientBrush.TabStop = true;
            rdbLinearGradientBrush.Text = "LinearGradientBrush";
            rdbLinearGradientBrush.UseVisualStyleBackColor = true;
            // 
            // rdbTextureBrush
            // 
            rdbTextureBrush.AutoSize = true;
            rdbTextureBrush.Location = new Point(25, 214);
            rdbTextureBrush.Name = "rdbTextureBrush";
            rdbTextureBrush.Size = new Size(136, 29);
            rdbTextureBrush.TabIndex = 2;
            rdbTextureBrush.TabStop = true;
            rdbTextureBrush.Text = "TextureBrush";
            rdbTextureBrush.UseVisualStyleBackColor = true;
            // 
            // rdbHatchBrush
            // 
            rdbHatchBrush.AutoSize = true;
            rdbHatchBrush.Location = new Point(25, 127);
            rdbHatchBrush.Name = "rdbHatchBrush";
            rdbHatchBrush.Size = new Size(127, 29);
            rdbHatchBrush.TabIndex = 1;
            rdbHatchBrush.TabStop = true;
            rdbHatchBrush.Text = "HatchBrush";
            rdbHatchBrush.UseVisualStyleBackColor = true;
            // 
            // rdbSolidBrush
            // 
            rdbSolidBrush.AutoSize = true;
            rdbSolidBrush.Checked = true;
            rdbSolidBrush.Location = new Point(25, 42);
            rdbSolidBrush.Name = "rdbSolidBrush";
            rdbSolidBrush.Size = new Size(121, 29);
            rdbSolidBrush.TabIndex = 0;
            rdbSolidBrush.TabStop = true;
            rdbSolidBrush.Text = "SolidBrush";
            rdbSolidBrush.UseVisualStyleBackColor = true;
            // 
            // grbPen
            // 
            grbPen.BackColor = SystemColors.ActiveBorder;
            grbPen.Controls.Add(btnColor);
            grbPen.Controls.Add(txtWidth);
            grbPen.Controls.Add(label1);
            grbPen.Location = new Point(14, 230);
            grbPen.Name = "grbPen";
            grbPen.Size = new Size(320, 191);
            grbPen.TabIndex = 3;
            grbPen.TabStop = false;
            grbPen.Text = "Pen";
            // 
            // btnColor
            // 
            btnColor.Location = new Point(80, 108);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(112, 34);
            btnColor.TabIndex = 2;
            btnColor.Text = "Color...";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(107, 40);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(150, 31);
            txtWidth.TabIndex = 1;
            txtWidth.Text = "1";
            txtWidth.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 43);
            label1.Name = "label1";
            label1.Size = new Size(60, 25);
            label1.TabIndex = 0;
            label1.Text = "Width";
            // 
            // grbShapes
            // 
            grbShapes.BackColor = SystemColors.ActiveBorder;
            grbShapes.Controls.Add(rdbEllipse);
            grbShapes.Controls.Add(rdbRectangle);
            grbShapes.Controls.Add(rdbLine);
            grbShapes.Location = new Point(14, 10);
            grbShapes.Name = "grbShapes";
            grbShapes.Size = new Size(320, 191);
            grbShapes.TabIndex = 0;
            grbShapes.TabStop = false;
            grbShapes.Text = "Shapes";
            // 
            // rdbEllipse
            // 
            rdbEllipse.AutoSize = true;
            rdbEllipse.Location = new Point(25, 112);
            rdbEllipse.Name = "rdbEllipse";
            rdbEllipse.Size = new Size(86, 29);
            rdbEllipse.TabIndex = 2;
            rdbEllipse.TabStop = true;
            rdbEllipse.Text = "Ellipse";
            rdbEllipse.UseVisualStyleBackColor = true;
            // 
            // rdbRectangle
            // 
            rdbRectangle.AutoSize = true;
            rdbRectangle.Location = new Point(25, 77);
            rdbRectangle.Name = "rdbRectangle";
            rdbRectangle.Size = new Size(113, 29);
            rdbRectangle.TabIndex = 1;
            rdbRectangle.TabStop = true;
            rdbRectangle.Text = "Rectangle";
            rdbRectangle.UseVisualStyleBackColor = true;
            // 
            // rdbLine
            // 
            rdbLine.AutoSize = true;
            rdbLine.Checked = true;
            rdbLine.Location = new Point(25, 42);
            rdbLine.Name = "rdbLine";
            rdbLine.Size = new Size(68, 29);
            rdbLine.TabIndex = 0;
            rdbLine.TabStop = true;
            rdbLine.Text = "Line";
            rdbLine.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1098, 911);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Paint += Form1_Paint;
            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
            panel1.ResumeLayout(false);
            grbBrushes.ResumeLayout(false);
            grbBrushes.PerformLayout();
            grbPen.ResumeLayout(false);
            grbPen.PerformLayout();
            grbShapes.ResumeLayout(false);
            grbShapes.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox grbShapes;
        private GroupBox grbBrushes;
        private RadioButton rdbLinearGradientBrush;
        private RadioButton rdbTextureBrush;
        private RadioButton rdbHatchBrush;
        private RadioButton rdbSolidBrush;
        private GroupBox grbPen;
        private Button btnColor;
        private TextBox txtWidth;
        private Label label1;
        private RadioButton rdbEllipse;
        private RadioButton rdbRectangle;
        private RadioButton rdbLine;
    }
}
