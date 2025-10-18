namespace Project_Final
{
    partial class PINChange
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PINChange));
            textConfirmPin = new RichTextBox();
            textNewPIn = new RichTextBox();
            label4 = new Label();
            textCurrentPin = new RichTextBox();
            label2 = new Label();
            label1 = new Label();
            buttonChangePIN = new Button();
            button3 = new Button();
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            button6 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // textConfirmPin
            // 
            textConfirmPin.BackColor = Color.FromArgb(28, 28, 28);
            textConfirmPin.BorderStyle = BorderStyle.None;
            textConfirmPin.Font = new Font("Segoe UI", 14F);
            textConfirmPin.ForeColor = Color.FromArgb(12, 206, 66);
            textConfirmPin.Location = new Point(461, 220);
            textConfirmPin.MaxLength = 4;
            textConfirmPin.Multiline = false;
            textConfirmPin.Name = "textConfirmPin";
            textConfirmPin.Size = new Size(242, 30);
            textConfirmPin.TabIndex = 2;
            textConfirmPin.Text = "";
            // 
            // textNewPIn
            // 
            textNewPIn.BackColor = Color.FromArgb(28, 28, 28);
            textNewPIn.BorderStyle = BorderStyle.None;
            textNewPIn.Font = new Font("Segoe UI", 14F);
            textNewPIn.ForeColor = Color.FromArgb(12, 206, 66);
            textNewPIn.Location = new Point(461, 154);
            textNewPIn.MaxLength = 4;
            textNewPIn.Multiline = false;
            textNewPIn.Name = "textNewPIn";
            textNewPIn.Size = new Size(242, 30);
            textNewPIn.TabIndex = 1;
            textNewPIn.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(19, 19, 19);
            label4.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(12, 206, 66);
            label4.Location = new Point(112, 220);
            label4.Name = "label4";
            label4.Size = new Size(205, 30);
            label4.TabIndex = 9;
            label4.Text = "Confirm New PIN :";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textCurrentPin
            // 
            textCurrentPin.BackColor = Color.FromArgb(28, 28, 28);
            textCurrentPin.BorderStyle = BorderStyle.None;
            textCurrentPin.Font = new Font("Segoe UI", 14F);
            textCurrentPin.ForeColor = Color.FromArgb(12, 206, 66);
            textCurrentPin.Location = new Point(461, 86);
            textCurrentPin.MaxLength = 4;
            textCurrentPin.Multiline = false;
            textCurrentPin.Name = "textCurrentPin";
            textCurrentPin.Size = new Size(242, 30);
            textCurrentPin.TabIndex = 0;
            textCurrentPin.Text = "";
            textCurrentPin.TextChanged += textCurrentPin_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(19, 19, 19);
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(12, 206, 66);
            label2.Location = new Point(112, 150);
            label2.Name = "label2";
            label2.Size = new Size(116, 30);
            label2.TabIndex = 10;
            label2.Text = "New PIN :";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(19, 19, 19);
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(12, 206, 66);
            label1.Location = new Point(112, 86);
            label1.Name = "label1";
            label1.Size = new Size(148, 30);
            label1.TabIndex = 11;
            label1.Text = "Current PIN :";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonChangePIN
            // 
            buttonChangePIN.BackColor = Color.FromArgb(19, 19, 19);
            buttonChangePIN.Cursor = Cursors.Hand;
            buttonChangePIN.FlatAppearance.BorderSize = 0;
            buttonChangePIN.FlatStyle = FlatStyle.Flat;
            buttonChangePIN.Image = (Image)resources.GetObject("buttonChangePIN.Image");
            buttonChangePIN.Location = new Point(331, 278);
            buttonChangePIN.Name = "buttonChangePIN";
            buttonChangePIN.Size = new Size(180, 55);
            buttonChangePIN.TabIndex = 3;
            buttonChangePIN.Text = "Change PIN";
            buttonChangePIN.UseVisualStyleBackColor = false;
            buttonChangePIN.Click += buttonChangePIN_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(18, 18, 18);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.FromArgb(18, 18, 18);
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(39, 23);
            button3.Name = "button3";
            button3.Size = new Size(125, 58);
            button3.TabIndex = 4;
            button3.Text = "Back";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(buttonChangePIN);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textConfirmPin);
            panel1.Controls.Add(textCurrentPin);
            panel1.Controls.Add(textNewPIn);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox3);
            panel1.Location = new Point(380, 202);
            panel1.Name = "panel1";
            panel1.Size = new Size(956, 457);
            panel1.TabIndex = 17;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(29, -32);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(777, 461);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 32;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(0, 674);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(781, 125);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 18;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(819, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(790, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(73, 222);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(284, 302);
            pictureBox5.TabIndex = 25;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImageLayout = ImageLayout.None;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(650, 20);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(241, 72);
            pictureBox4.TabIndex = 29;
            pictureBox4.TabStop = false;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(18, 18, 18);
            button6.Cursor = Cursors.Hand;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button6.ForeColor = Color.FromArgb(18, 18, 18);
            button6.Image = (Image)resources.GetObject("button6.Image");
            button6.Location = new Point(1320, 675);
            button6.Name = "button6";
            button6.Size = new Size(167, 98);
            button6.TabIndex = 5;
            button6.Text = "EXIT";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // PINChange
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 18);
            ClientSize = new Size(1500, 800);
            Controls.Add(button6);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox1);
            Controls.Add(button3);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5);
            Name = "PINChange";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PINChange";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private RichTextBox textConfirmPin;
        private RichTextBox textNewPIn;
        private Label label4;
        private RichTextBox textCurrentPin;
        private Label label2;
        private Label label1;
        private Button buttonChangePIN;
        private Button button3;
        private Panel panel1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private Button button6;
    }
}