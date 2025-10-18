namespace Project_Final
{
    partial class Withdraw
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Withdraw));
            button3 = new Button();
            button1 = new Button();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            labelBalance = new Label();
            pictureBox3 = new PictureBox();
            pictureBox5 = new PictureBox();
            panel1 = new Panel();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            textWithdrawAmount = new TextBox();
            button6 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(18, 18, 18);
            button3.Cursor = Cursors.Hand;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button3.ForeColor = Color.FromArgb(18, 18, 18);
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(28, 28);
            button3.Name = "button3";
            button3.Size = new Size(129, 58);
            button3.TabIndex = 2;
            button3.Text = "Back";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(19, 19, 19);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(18, 18, 18);
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(721, 472);
            button1.Name = "button1";
            button1.Size = new Size(170, 89);
            button1.TabIndex = 1;
            button1.Text = "Withdraw";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(19, 19, 19);
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(12, 206, 66);
            label2.Location = new Point(581, 420);
            label2.Name = "label2";
            label2.Size = new Size(157, 30);
            label2.TabIndex = 3;
            label2.Text = "Enter Amount";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(19, 19, 19);
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(12, 206, 66);
            label1.Location = new Point(581, 315);
            label1.Name = "label1";
            label1.Size = new Size(93, 30);
            label1.TabIndex = 3;
            label1.Text = "Balance";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(122, 238);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(281, 300);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // labelBalance
            // 
            labelBalance.AutoSize = true;
            labelBalance.BackColor = Color.FromArgb(28, 28, 28);
            labelBalance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelBalance.ForeColor = Color.FromArgb(12, 206, 66);
            labelBalance.Location = new Point(810, 319);
            labelBalance.Name = "labelBalance";
            labelBalance.Size = new Size(0, 25);
            labelBalance.TabIndex = 100;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(810, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(693, 100);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 26;
            pictureBox3.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(-1, 675);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(781, 125);
            pictureBox5.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox5.TabIndex = 25;
            pictureBox5.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1500, 125);
            panel1.TabIndex = 27;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImageLayout = ImageLayout.None;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(650, 20);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(241, 72);
            pictureBox4.TabIndex = 28;
            pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(435, 202);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(767, 430);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 30;
            pictureBox2.TabStop = false;
            // 
            // textWithdrawAmount
            // 
            textWithdrawAmount.BackColor = Color.FromArgb(28, 28, 28);
            textWithdrawAmount.BorderStyle = BorderStyle.None;
            textWithdrawAmount.Font = new Font("Segoe UI", 14F);
            textWithdrawAmount.ForeColor = Color.FromArgb(12, 206, 66);
            textWithdrawAmount.Location = new Point(810, 424);
            textWithdrawAmount.MaxLength = 5;
            textWithdrawAmount.Name = "textWithdrawAmount";
            textWithdrawAmount.Size = new Size(223, 25);
            textWithdrawAmount.TabIndex = 0;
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
            button6.TabIndex = 3;
            button6.Text = "EXIT";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // Withdraw
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 18);
            ClientSize = new Size(1500, 800);
            Controls.Add(button6);
            Controls.Add(textWithdrawAmount);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox1);
            Controls.Add(labelBalance);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(panel1);
            Controls.Add(pictureBox2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Withdraw";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Withdraw";
            Load += Withdraw_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Button button1;
        private Button button3;
        private Label labelBalance;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private Panel panel1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private TextBox textWithdrawAmount;
        private Button button6;
    }
}