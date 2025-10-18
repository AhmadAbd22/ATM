namespace Project_Final
{
    partial class BalanceInquiry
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BalanceInquiry));
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            labelBalanceacc = new Label();
            labelBalnceName = new Label();
            labelBalnceAvail = new Label();
            button3 = new Button();
            panel2 = new Panel();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox5 = new PictureBox();
            button6 = new Button();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(19, 19, 19);
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(12, 206, 66);
            label1.Location = new Point(538, 256);
            label1.Name = "label1";
            label1.Size = new Size(201, 30);
            label1.TabIndex = 7;
            label1.Text = "Account Number :";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(19, 19, 19);
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(12, 206, 66);
            label2.Location = new Point(538, 365);
            label2.Name = "label2";
            label2.Size = new Size(254, 30);
            label2.TabIndex = 7;
            label2.Text = "Account Holder Name :";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(19, 19, 19);
            label4.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(12, 206, 66);
            label4.Location = new Point(538, 479);
            label4.Name = "label4";
            label4.Size = new Size(206, 30);
            label4.TabIndex = 7;
            label4.Text = "Available Balance :";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelBalanceacc
            // 
            labelBalanceacc.AutoSize = true;
            labelBalanceacc.BackColor = Color.FromArgb(19, 19, 19);
            labelBalanceacc.Font = new Font("Segoe UI", 16F);
            labelBalanceacc.ForeColor = Color.FromArgb(12, 206, 66);
            labelBalanceacc.Location = new Point(880, 256);
            labelBalanceacc.Name = "labelBalanceacc";
            labelBalanceacc.Size = new Size(0, 30);
            labelBalanceacc.TabIndex = 1;
            // 
            // labelBalnceName
            // 
            labelBalnceName.AutoSize = true;
            labelBalnceName.BackColor = Color.FromArgb(19, 19, 19);
            labelBalnceName.Font = new Font("Segoe UI", 16F);
            labelBalnceName.ForeColor = Color.FromArgb(12, 206, 66);
            labelBalnceName.Location = new Point(880, 365);
            labelBalnceName.Name = "labelBalnceName";
            labelBalnceName.Size = new Size(0, 30);
            labelBalnceName.TabIndex = 2;
            // 
            // labelBalnceAvail
            // 
            labelBalnceAvail.AutoSize = true;
            labelBalnceAvail.BackColor = Color.FromArgb(19, 19, 19);
            labelBalnceAvail.Font = new Font("Segoe UI", 16F);
            labelBalnceAvail.ForeColor = Color.FromArgb(12, 206, 66);
            labelBalnceAvail.Location = new Point(880, 479);
            labelBalnceAvail.Name = "labelBalnceAvail";
            labelBalnceAvail.Size = new Size(0, 30);
            labelBalnceAvail.TabIndex = 3;
            labelBalnceAvail.Click += labelBalnceAvail_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(18, 18, 18);
            button3.Cursor = Cursors.Hand;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.FromArgb(18, 18, 18);
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(28, 28);
            button3.Name = "button3";
            button3.Size = new Size(125, 58);
            button3.TabIndex = 17;
            button3.Text = "Back";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(button3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1500, 125);
            panel2.TabIndex = 30;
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
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(0, 675);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(781, 125);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 29;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(388, 158);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(777, 461);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 32;
            pictureBox1.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(67, 208);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(284, 302);
            pictureBox5.TabIndex = 33;
            pictureBox5.TabStop = false;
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
            button6.TabIndex = 34;
            button6.Text = "EXIT";
            button6.UseVisualStyleBackColor = false;
            // 
            // BalanceInquiry
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 18);
            ClientSize = new Size(1500, 800);
            Controls.Add(button6);
            Controls.Add(pictureBox5);
            Controls.Add(panel2);
            Controls.Add(pictureBox3);
            Controls.Add(labelBalnceAvail);
            Controls.Add(labelBalnceName);
            Controls.Add(labelBalanceacc);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BalanceInquiry";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BalanceInquiry";
            Load += BalanceInquiry_Load;
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label4;
        private Label labelBalanceacc;
        private Label labelBalnceName;
        private Label labelBalnceAvail;
        private Button button3;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private Button button6;
    }
}