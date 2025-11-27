namespace Buoi03_Bai_6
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
            groupBox1 = new GroupBox();
            txtNhap = new TextBox();
            btnThem = new Button();
            btnXoa = new Button();
            lstTen = new ListBox();
            txtKetQua = new TextBox();
            btnChonMauChu = new Button();
            btnMauNen = new Button();
            btnChonFont = new Button();
            btnDong = new Button();
            colorDialog1 = new ColorDialog();
            colorDialog2 = new ColorDialog();
            fontDialog1 = new FontDialog();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtNhap);
            groupBox1.Location = new Point(117, 47);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 44);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhap chuoi";
            // 
            // txtNhap
            // 
            txtNhap.Location = new Point(27, 15);
            txtNhap.Name = "txtNhap";
            txtNhap.Size = new Size(154, 23);
            txtNhap.TabIndex = 0;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(117, 97);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 1;
            btnThem.Text = "Them";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(223, 97);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // lstTen
            // 
            lstTen.FormattingEnabled = true;
            lstTen.ItemHeight = 15;
            lstTen.Items.AddRange(new object[] { "Ta Nguyen Thanh Tin", "Tran Quang Toan", "Nguyen Hoang Uy", "Thai Vinh Nghi", "Vo Hoang Quan", "Nguyen Van Chi Hao", "Nguyen Ngoc Tai" });
            lstTen.Location = new Point(138, 144);
            lstTen.Name = "lstTen";
            lstTen.Size = new Size(120, 94);
            lstTen.TabIndex = 3;
            lstTen.SelectedIndexChanged += lstTen_SelectedIndexChanged;
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(357, 32);
            txtKetQua.Multiline = true;
            txtKetQua.Name = "txtKetQua";
            txtKetQua.Size = new Size(290, 100);
            txtKetQua.TabIndex = 4;
            // 
            // btnChonMauChu
            // 
            btnChonMauChu.ForeColor = SystemColors.ActiveCaptionText;
            btnChonMauChu.Location = new Point(364, 149);
            btnChonMauChu.Name = "btnChonMauChu";
            btnChonMauChu.Size = new Size(107, 23);
            btnChonMauChu.TabIndex = 5;
            btnChonMauChu.Text = "Chon Mau Chu";
            btnChonMauChu.UseVisualStyleBackColor = true;
            btnChonMauChu.Click += btnChonMauChu_Click;
            // 
            // btnMauNen
            // 
            btnMauNen.Location = new Point(477, 149);
            btnMauNen.Name = "btnMauNen";
            btnMauNen.Size = new Size(106, 23);
            btnMauNen.TabIndex = 6;
            btnMauNen.Text = "Chon mau nen";
            btnMauNen.UseVisualStyleBackColor = true;
            btnMauNen.Click += btnMauNen_Click;
            // 
            // btnChonFont
            // 
            btnChonFont.Location = new Point(589, 149);
            btnChonFont.Name = "btnChonFont";
            btnChonFont.Size = new Size(75, 23);
            btnChonFont.TabIndex = 7;
            btnChonFont.Text = "Chon font";
            btnChonFont.UseVisualStyleBackColor = true;
            btnChonFont.Click += btnChonFont_Click;
            // 
            // btnDong
            // 
            btnDong.Location = new Point(471, 187);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(75, 23);
            btnDong.TabIndex = 8;
            btnDong.Text = "Dong";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // colorDialog1
            // 
            colorDialog1.Color = Color.RosyBrown;
            // 
            // colorDialog2
            // 
            colorDialog2.Color = Color.Silver;
            // 
            // fontDialog1
            // 
            fontDialog1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDong);
            Controls.Add(btnChonFont);
            Controls.Add(btnMauNen);
            Controls.Add(btnChonMauChu);
            Controls.Add(txtKetQua);
            Controls.Add(lstTen);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "controls";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtNhap;
        private Button btnThem;
        private Button btnXoa;
        private ListBox lstTen;
        private TextBox txtKetQua;
        private Button btnChonMauChu;
        private Button btnMauNen;
        private Button btnChonFont;
        private Button btnDong;
        private ColorDialog colorDialog1;
        private ColorDialog colorDialog2;
        private FontDialog fontDialog1;
    }
}
