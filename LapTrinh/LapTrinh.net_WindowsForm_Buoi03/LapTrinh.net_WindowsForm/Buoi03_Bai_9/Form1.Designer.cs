namespace Buoi03_Bai_9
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
            groupBox1 = new GroupBox();
            dtpNgaysinh = new DateTimePicker();
            rdodilam = new RadioButton();
            rdodihoc = new RadioButton();
            label8 = new Label();
            txtemails = new TextBox();
            txtDienThoai = new TextBox();
            label7 = new Label();
            label6 = new Label();
            txtDiachi = new TextBox();
            label5 = new Label();
            label4 = new Label();
            groupBox2 = new GroupBox();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            txtHoten = new TextBox();
            label3 = new Label();
            label2 = new Label();
            btnHienThongTin = new Button();
            btnThoat = new Button();
            groupBox3 = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(202, 24);
            label1.Name = "label1";
            label1.Size = new Size(126, 15);
            label1.TabIndex = 0;
            label1.Text = "THONG TIN CA NHAN";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpNgaysinh);
            groupBox1.Controls.Add(rdodilam);
            groupBox1.Controls.Add(rdodihoc);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtemails);
            groupBox1.Controls.Add(txtDienThoai);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtDiachi);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(txtHoten);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 42);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(549, 286);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thong Tin:";
            // 
            // dtpNgaysinh
            // 
            dtpNgaysinh.Location = new Point(113, 100);
            dtpNgaysinh.Name = "dtpNgaysinh";
            dtpNgaysinh.Size = new Size(200, 23);
            dtpNgaysinh.TabIndex = 15;
            // 
            // rdodilam
            // 
            rdodilam.AutoSize = true;
            rdodilam.Location = new Point(215, 199);
            rdodilam.Name = "rdodilam";
            rdodilam.Size = new Size(89, 19);
            rdodilam.TabIndex = 14;
            rdodilam.TabStop = true;
            rdodilam.Text = "Dang di lam";
            rdodilam.UseVisualStyleBackColor = true;
            // 
            // rdodihoc
            // 
            rdodihoc.AutoSize = true;
            rdodihoc.Location = new Point(115, 201);
            rdodihoc.Name = "rdodihoc";
            rdodihoc.Size = new Size(89, 19);
            rdodihoc.TabIndex = 13;
            rdodihoc.TabStop = true;
            rdodihoc.Text = "Dang di hoc";
            rdodihoc.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(38, 201);
            label8.Name = "label8";
            label8.Size = new Size(65, 15);
            label8.TabIndex = 12;
            label8.Text = "Tinh Trang:";
            // 
            // txtemails
            // 
            txtemails.Location = new Point(98, 174);
            txtemails.Name = "txtemails";
            txtemails.Size = new Size(100, 23);
            txtemails.TabIndex = 11;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(107, 150);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(100, 23);
            txtDienThoai.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(37, 177);
            label7.Name = "label7";
            label7.Size = new Size(39, 15);
            label7.TabIndex = 9;
            label7.Text = "Email:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(37, 153);
            label6.Name = "label6";
            label6.Size = new Size(64, 15);
            label6.TabIndex = 8;
            label6.Text = "Dien thoai:";
            // 
            // txtDiachi
            // 
            txtDiachi.Location = new Point(98, 127);
            txtDiachi.Name = "txtDiachi";
            txtDiachi.Size = new Size(100, 23);
            txtDiachi.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 128);
            label5.Name = "label5";
            label5.Size = new Size(46, 15);
            label5.TabIndex = 6;
            label5.Text = "Dia chi:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 102);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 4;
            label4.Text = "Ngay sinh:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rdoNu);
            groupBox2.Controls.Add(rdoNam);
            groupBox2.Location = new Point(84, 54);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 43);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(97, 18);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 1;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nu";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(16, 18);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 0;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // txtHoten
            // 
            txtHoten.Location = new Point(84, 25);
            txtHoten.Name = "txtHoten";
            txtHoten.Size = new Size(100, 23);
            txtHoten.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 54);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 1;
            label3.Text = "Gioi tinh:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 28);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 0;
            label2.Text = "Ho ten:";
            // 
            // btnHienThongTin
            // 
            btnHienThongTin.Location = new Point(99, 330);
            btnHienThongTin.Name = "btnHienThongTin";
            btnHienThongTin.Size = new Size(97, 23);
            btnHienThongTin.TabIndex = 2;
            btnHienThongTin.Text = "Hien thong tin";
            btnHienThongTin.UseVisualStyleBackColor = true;
            btnHienThongTin.Click += btnHienThongTin_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(228, 331);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 3;
            btnThoat.Text = "Thoat";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(pictureBox1);
            groupBox3.Location = new Point(578, 42);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 246);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Hinh anh:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Autumn__13_;
            pictureBox1.Location = new Point(49, 42);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 137);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox3);
            Controls.Add(btnThoat);
            Controls.Add(btnHienThongTin);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Bai 3.9";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label4;
        private GroupBox groupBox2;
        private RadioButton rdoNu;
        private RadioButton rdoNam;
        private TextBox txtHoten;
        private Label label3;
        private Label label2;
        private RadioButton rdodilam;
        private RadioButton rdodihoc;
        private Label label8;
        private TextBox txtemails;
        private TextBox txtDienThoai;
        private Label label7;
        private Label label6;
        private TextBox txtDiachi;
        private Label label5;
        private Button btnHienThongTin;
        private Button btnThoat;
        private GroupBox groupBox3;
        private DateTimePicker dtpNgaysinh;
        private PictureBox pictureBox1;
    }
}
