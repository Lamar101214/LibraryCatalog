namespace LibraryCatalog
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
            panel2 = new Panel();
            panel1 = new Panel();
            button5 = new ReaLTaiizor.Controls.Button();
            button4 = new ReaLTaiizor.Controls.Button();
            button3 = new ReaLTaiizor.Controls.Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtCOPIES = new TextBox();
            txtYEAR = new TextBox();
            txtAUTHOR = new TextBox();
            txtTITLE = new TextBox();
            txtISBN = new TextBox();
            panel3 = new Panel();
            listBox1 = new ListBox();
            panel4 = new Panel();
            txtDetails = new TextBox();
            button1 = new ReaLTaiizor.Controls.Button();
            button2 = new ReaLTaiizor.Controls.Button();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.Beige;
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(803, 64);
            panel2.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Beige;
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtCOPIES);
            panel1.Controls.Add(txtYEAR);
            panel1.Controls.Add(txtAUTHOR);
            panel1.Controls.Add(txtTITLE);
            panel1.Controls.Add(txtISBN);
            panel1.Location = new Point(12, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(357, 285);
            panel1.TabIndex = 2;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(47, 79, 47);
            button5.BorderColor = Color.FromArgb(47, 79, 47);
            button5.EnteredBorderColor = Color.FromArgb(47, 79, 47);
            button5.EnteredColor = Color.FromArgb(47, 79, 47);
            button5.Font = new Font("Impact", 9F);
            button5.Image = null;
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.InactiveColor = Color.FromArgb(47, 79, 47);
            button5.Location = new Point(253, 230);
            button5.Name = "button5";
            button5.PressedBorderColor = Color.FromArgb(47, 79, 47);
            button5.PressedColor = Color.FromArgb(47, 79, 47);
            button5.Size = new Size(98, 40);
            button5.TabIndex = 12;
            button5.Text = "REMOVE BOOK";
            button5.TextAlignment = StringAlignment.Center;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(47, 79, 47);
            button4.BorderColor = Color.FromArgb(47, 79, 47);
            button4.EnteredBorderColor = Color.FromArgb(47, 79, 47);
            button4.EnteredColor = Color.FromArgb(47, 79, 47);
            button4.Font = new Font("Impact", 9F);
            button4.Image = null;
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.InactiveColor = Color.FromArgb(47, 79, 47);
            button4.Location = new Point(133, 230);
            button4.Name = "button4";
            button4.PressedBorderColor = Color.FromArgb(47, 79, 47);
            button4.PressedColor = Color.FromArgb(47, 79, 47);
            button4.Size = new Size(98, 40);
            button4.TabIndex = 11;
            button4.Text = "CLEAR FIELDS";
            button4.TextAlignment = StringAlignment.Center;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(47, 79, 47);
            button3.BorderColor = Color.FromArgb(47, 79, 47);
            button3.EnteredBorderColor = Color.FromArgb(47, 79, 47);
            button3.EnteredColor = Color.FromArgb(47, 79, 47);
            button3.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Image = null;
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.InactiveColor = Color.FromArgb(47, 79, 47);
            button3.Location = new Point(19, 230);
            button3.Name = "button3";
            button3.PressedBorderColor = Color.FromArgb(47, 79, 47);
            button3.PressedColor = Color.FromArgb(47, 79, 47);
            button3.Size = new Size(98, 40);
            button3.TabIndex = 10;
            button3.Text = "ADD BOOK";
            button3.TextAlignment = StringAlignment.Center;
            button3.Click += button3_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Impact", 12F);
            label5.ForeColor = Color.FromArgb(47, 79, 47);
            label5.Location = new Point(20, 185);
            label5.Name = "label5";
            label5.Size = new Size(119, 20);
            label5.TabIndex = 9;
            label5.Text = "COPIES AVAILABLE";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Impact", 12F);
            label4.ForeColor = Color.FromArgb(47, 79, 47);
            label4.Location = new Point(20, 141);
            label4.Name = "label4";
            label4.Size = new Size(113, 20);
            label4.TabIndex = 8;
            label4.Text = "YEAR PUBLISHED";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 12F);
            label3.ForeColor = Color.FromArgb(47, 79, 47);
            label3.Location = new Point(20, 98);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 7;
            label3.Text = "AUTHOR";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 12F);
            label2.ForeColor = Color.FromArgb(47, 79, 47);
            label2.Location = new Point(18, 58);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 6;
            label2.Text = "TITLE";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Beige;
            label1.Font = new Font("Impact", 12F);
            label1.ForeColor = Color.FromArgb(47, 79, 47);
            label1.Location = new Point(19, 18);
            label1.Name = "label1";
            label1.Size = new Size(40, 20);
            label1.TabIndex = 5;
            label1.Text = "ISBN";
            // 
            // txtCOPIES
            // 
            txtCOPIES.Location = new Point(146, 182);
            txtCOPIES.Name = "txtCOPIES";
            txtCOPIES.Size = new Size(205, 23);
            txtCOPIES.TabIndex = 4;
            // 
            // txtYEAR
            // 
            txtYEAR.Location = new Point(146, 141);
            txtYEAR.Name = "txtYEAR";
            txtYEAR.Size = new Size(205, 23);
            txtYEAR.TabIndex = 3;
            // 
            // txtAUTHOR
            // 
            txtAUTHOR.Location = new Point(146, 95);
            txtAUTHOR.Name = "txtAUTHOR";
            txtAUTHOR.Size = new Size(205, 23);
            txtAUTHOR.TabIndex = 2;
            // 
            // txtTITLE
            // 
            txtTITLE.Location = new Point(146, 55);
            txtTITLE.Name = "txtTITLE";
            txtTITLE.Size = new Size(205, 23);
            txtTITLE.TabIndex = 1;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(146, 15);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(205, 23);
            txtISBN.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Beige;
            panel3.Controls.Add(listBox1);
            panel3.Location = new Point(375, 80);
            panel3.Name = "panel3";
            panel3.Size = new Size(416, 285);
            panel3.TabIndex = 3;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 13);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(390, 259);
            listBox1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Beige;
            panel4.Controls.Add(txtDetails);
            panel4.Location = new Point(12, 371);
            panel4.Name = "panel4";
            panel4.Size = new Size(481, 131);
            panel4.TabIndex = 3;
            // 
            // txtDetails
            // 
            txtDetails.Location = new Point(3, 3);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.Size = new Size(478, 125);
            txtDetails.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Beige;
            button1.BorderColor = Color.Beige;
            button1.EnteredBorderColor = Color.Beige;
            button1.EnteredColor = Color.Beige;
            button1.Font = new Font("Impact", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Image = null;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.InactiveColor = Color.Beige;
            button1.Location = new Point(499, 391);
            button1.Name = "button1";
            button1.PressedBorderColor = Color.Beige;
            button1.PressedColor = Color.Beige;
            button1.Size = new Size(289, 40);
            button1.TabIndex = 4;
            button1.Text = "BORROW BOOK";
            button1.TextAlignment = StringAlignment.Center;
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.BorderColor = Color.Beige;
            button2.EnteredBorderColor = Color.Beige;
            button2.EnteredColor = Color.Beige;
            button2.Font = new Font("Impact", 12F);
            button2.Image = null;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.InactiveColor = Color.Beige;
            button2.Location = new Point(499, 448);
            button2.Name = "button2";
            button2.PressedBorderColor = Color.Beige;
            button2.PressedColor = Color.Beige;
            button2.Size = new Size(289, 40);
            button2.TabIndex = 5;
            button2.Text = "RETURN BOOK";
            button2.TextAlignment = StringAlignment.Center;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(47, 79, 47);
            ClientSize = new Size(803, 514);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Panel panel1;
        private Panel panel3;
        private Panel panel4;
        private ReaLTaiizor.Controls.Button button1;
        private ReaLTaiizor.Controls.Button button2;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtCOPIES;
        private TextBox txtYEAR;
        private TextBox txtAUTHOR;
        private TextBox txtTITLE;
        private TextBox txtISBN;
        private ReaLTaiizor.Controls.Button button3;
        private ReaLTaiizor.Controls.Button button5;
        private ReaLTaiizor.Controls.Button button4;
        private ListBox listBox1;
        private TextBox txtDetails;
    }
}
