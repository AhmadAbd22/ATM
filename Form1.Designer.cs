namespace Project_Final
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            TextAccountNumber = new Label();
            accountPinText = new TextBox();
            accountNumberText = new TextBox();
            LoginButton = new Button();
            TextPIN = new Label();
            pictureBox5 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox3 = new PictureBox();
            panel2 = new Panel();
            pictureBox4 = new PictureBox();
            button6 = new Button();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(TextAccountNumber);
            panel1.Controls.Add(accountPinText);
            panel1.Controls.Add(accountNumberText);
            panel1.Controls.Add(LoginButton);
            panel1.Controls.Add(TextPIN);
            panel1.Controls.Add(pictureBox5);
            panel1.Location = new Point(340, 177);
            panel1.Name = "panel1";
            panel1.Size = new Size(975, 473);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // TextAccountNumber
            // 
            TextAccountNumber.AutoSize = true;
            TextAccountNumber.BackColor = Color.FromArgb(19, 19, 19);
            TextAccountNumber.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            TextAccountNumber.ForeColor = Color.FromArgb(12, 206, 66);
            TextAccountNumber.Location = new Point(288, 93);
            TextAccountNumber.Name = "TextAccountNumber";
            TextAccountNumber.Size = new Size(189, 30);
            TextAccountNumber.TabIndex = 1;
            TextAccountNumber.Text = "Account Number";
            TextAccountNumber.TextAlign = ContentAlignment.MiddleCenter;
            TextAccountNumber.Click += label1_Click;
            // 
            // accountPinText
            // 
            accountPinText.AcceptsTab = true;
            accountPinText.BackColor = Color.FromArgb(28, 28, 28);
            accountPinText.BorderStyle = BorderStyle.None;
            accountPinText.Font = new Font("Segoe UI", 14F);
            accountPinText.ForeColor = Color.FromArgb(12, 206, 66);
            accountPinText.Location = new Point(504, 244);
            accountPinText.MaxLength = 4;
            accountPinText.Name = "accountPinText";
            accountPinText.PasswordChar = '*';
            accountPinText.Size = new Size(223, 25);
            accountPinText.TabIndex = 1;
            accountPinText.TextChanged += accountPinText_TextChanged;
            // 
            // accountNumberText
            // 
            accountNumberText.AcceptsTab = true;
            accountNumberText.BackColor = Color.FromArgb(28, 28, 28);
            accountNumberText.BorderStyle = BorderStyle.None;
            accountNumberText.Font = new Font("Segoe UI", 14F);
            accountNumberText.ForeColor = Color.FromArgb(12, 206, 66);
            accountNumberText.Location = new Point(504, 98);
            accountNumberText.MaxLength = 5;
            accountNumberText.Name = "accountNumberText";
            accountNumberText.Size = new Size(223, 25);
            accountNumberText.TabIndex = 0;
            accountNumberText.TextChanged += textBox1_TextChanged;
            // 
            // LoginButton
            // 
            LoginButton.BackColor = Color.FromArgb(19, 19, 19);
            LoginButton.Cursor = Cursors.Hand;
            LoginButton.FlatStyle = FlatStyle.Flat;
            LoginButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            LoginButton.ForeColor = Color.FromArgb(18, 18, 18);
            LoginButton.Image = (Image)resources.GetObject("LoginButton.Image");
            LoginButton.Location = new Point(272, 343);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(128, 61);
            LoginButton.TabIndex = 2;
            LoginButton.Text = "Confirm";
            LoginButton.UseVisualStyleBackColor = false;
            LoginButton.Click += LoginButton_Click;
            // 
            // TextPIN
            // 
            TextPIN.AutoSize = true;
            TextPIN.BackColor = Color.FromArgb(19, 19, 19);
            TextPIN.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            TextPIN.ForeColor = Color.FromArgb(12, 206, 66);
            TextPIN.Location = new Point(288, 240);
            TextPIN.Name = "TextPIN";
            TextPIN.Size = new Size(51, 30);
            TextPIN.TabIndex = 1;
            TextPIN.Text = "PIN";
            TextPIN.TextAlign = ContentAlignment.MiddleCenter;
            TextPIN.Click += label1_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(48, 24);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(908, 430);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 29;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(61, 256);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(273, 315);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(1, 674);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(781, 125);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 20;
            pictureBox3.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(pictureBox2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1500, 125);
            panel2.TabIndex = 28;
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
            pictureBox4.Click += pictureBox4_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(18, 18, 18);
            button6.Cursor = Cursors.Hand;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button6.ForeColor = Color.FromArgb(18, 18, 18);
            button6.Image = (Image)resources.GetObject("button6.Image");
            button6.Location = new Point(12, 12);
            button6.Name = "button6";
            button6.Size = new Size(167, 98);
            button6.TabIndex = 3;
            button6.Text = "EXIT";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(810, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(693, 100);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 26;
            pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 18);
            ClientSize = new Size(1500, 800);
            Controls.Add(panel2);
            Controls.Add(pictureBox3);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label TextAccountNumber;
        private Label TextPIN;
        private PictureBox pictureBox1;
        private TextBox accountNumberText;
        private TextBox accountPinText;
        private Button LoginButton;
        private PictureBox pictureBox3;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox5;
        private Button button6;
        private PictureBox pictureBox4;
    }
}
