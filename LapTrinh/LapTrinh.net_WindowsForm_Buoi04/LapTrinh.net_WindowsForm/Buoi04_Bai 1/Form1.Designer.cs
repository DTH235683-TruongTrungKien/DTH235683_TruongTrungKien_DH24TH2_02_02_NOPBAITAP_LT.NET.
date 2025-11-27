namespace Buoi04_Bai_1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnNhap = new Button();
            txtNhap = new TextBox();
            btnIn = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            btnSXGiam = new Button();
            btnSXTang = new Button();
            btnSum = new Button();
            btnSHH = new Button();
            btnSNT = new Button();   // ✅ đồng bộ với code C#
            btnDemSoLe = new Button();
            btnDemSoChan = new Button();
            btnUCLN = new Button();
            btnTBMang = new Button();
            btnMin = new Button();
            btnMax = new Button();
            lblkq = new Label();
            lblketqua = new TextBox();
            SuspendLayout();
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(40, 30);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(120, 25);
            btnNhap.TabIndex = 0;
            btnNhap.Text = "Nhập 1 phần tử";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // txtNhap
            // 
            txtNhap.Location = new Point(170, 30);
            txtNhap.Name = "txtNhap";
            txtNhap.Size = new Size(100, 23);
            txtNhap.TabIndex = 1;
            // 
            // btnIn
            // 
            btnIn.Location = new Point(290, 30);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(80, 25);
            btnIn.TabIndex = 2;
            btnIn.Text = "In mảng";
            btnIn.UseVisualStyleBackColor = true;
            btnIn.Click += btnIn_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(380, 30);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(80, 25);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(470, 30);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(80, 25);
            btnThoat.TabIndex = 4;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnSXGiam
            // 
            btnSXGiam.Location = new Point(470, 70);
            btnSXGiam.Name = "btnSXGiam";
            btnSXGiam.Size = new Size(120, 25);
            btnSXGiam.TabIndex = 5;
            btnSXGiam.Text = "Sắp xếp giảm";
            btnSXGiam.UseVisualStyleBackColor = true;
            btnSXGiam.Click += btnSXGiam_Click;
            // 
            // btnSXTang
            // 
            btnSXTang.Location = new Point(470, 100);
            btnSXTang.Name = "btnSXTang";
            btnSXTang.Size = new Size(120, 25);
            btnSXTang.TabIndex = 6;
            btnSXTang.Text = "Sắp xếp tăng";
            btnSXTang.UseVisualStyleBackColor = true;
            btnSXTang.Click += btnSXTang_Click;
            // 
            // btnSum
            // 
            btnSum.Location = new Point(470, 130);
            btnSum.Name = "btnSum";
            btnSum.Size = new Size(120, 25);
            btnSum.TabIndex = 7;
            btnSum.Text = "Tổng mảng";
            btnSum.UseVisualStyleBackColor = true;
            btnSum.Click += btnSum_Click;
            // 
            // btnSHH
            // 
            btnSHH.Location = new Point(340, 130);
            btnSHH.Name = "btnSHH";
            btnSHH.Size = new Size(120, 25);
            btnSHH.TabIndex = 8;
            btnSHH.Text = "Số hoàn hảo";
            btnSHH.UseVisualStyleBackColor = true;
            btnSHH.Click += btnSHH_Click;
            // 
            // btnSNT
            // 
            btnSNT.Location = new Point(210, 130);
            btnSNT.Name = "btnSNT";
            btnSNT.Size = new Size(120, 25);
            btnSNT.TabIndex = 9;
            btnSNT.Text = "Số nguyên tố";
            btnSNT.UseVisualStyleBackColor = true;
            btnSNT.Click += btnSNT_Click;
            // 
            // btnDemSoLe
            // 
            btnDemSoLe.Location = new Point(110, 130);
            btnDemSoLe.Name = "btnDemSoLe";
            btnDemSoLe.Size = new Size(90, 25);
            btnDemSoLe.TabIndex = 10;
            btnDemSoLe.Text = "Đếm số lẻ";
            btnDemSoLe.UseVisualStyleBackColor = true;
            btnDemSoLe.Click += btnDemSoLe_Click;
            // 
            // btnDemSoChan
            // 
            btnDemSoChan.Location = new Point(10, 130);
            btnDemSoChan.Name = "btnDemSoChan";
            btnDemSoChan.Size = new Size(90, 25);
            btnDemSoChan.TabIndex = 11;
            btnDemSoChan.Text = "Đếm số chẵn";
            btnDemSoChan.UseVisualStyleBackColor = true;
            btnDemSoChan.Click += btnDemSoChan_Click;
            // 
            // btnUCLN
            // 
            btnUCLN.Location = new Point(10, 170);
            btnUCLN.Name = "btnUCLN";
            btnUCLN.Size = new Size(150, 25);
            btnUCLN.TabIndex = 12;
            btnUCLN.Text = "UCLN 2 phần tử đầu";
            btnUCLN.UseVisualStyleBackColor = true;
            btnUCLN.Click += btnUCLN_Click;
            // 
            // btnTBMang
            // 
            btnTBMang.Location = new Point(170, 170);
            btnTBMang.Name = "btnTBMang";
            btnTBMang.Size = new Size(120, 25);
            btnTBMang.TabIndex = 13;
            btnTBMang.Text = "Trung bình mảng";
            btnTBMang.UseVisualStyleBackColor = true;
            btnTBMang.Click += btnTBMang_Click;
            // 
            // btnMin
            // 
            btnMin.Location = new Point(300, 170);
            btnMin.Name = "btnMin";
            btnMin.Size = new Size(100, 25);
            btnMin.TabIndex = 14;
            btnMin.Text = "Số nhỏ nhất";
            btnMin.UseVisualStyleBackColor = true;
            btnMin.Click += btnMin_Click;
            // 
            // btnMax
            // 
            btnMax.Location = new Point(410, 170);
            btnMax.Name = "btnMax";
            btnMax.Size = new Size(100, 25);
            btnMax.TabIndex = 15;
            btnMax.Text = "Số lớn nhất";
            btnMax.UseVisualStyleBackColor = true;
            btnMax.Click += btnMax_Click;
            // 
            // lblkq
            // 
            lblkq.AutoSize = true;
            lblkq.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblkq.Location = new Point(40, 80);
            lblkq.Name = "lblkq";
            lblkq.Size = new Size(0, 25);
            lblkq.TabIndex = 16;
            // 
            // lblketqua
            // 
            lblketqua.Location = new Point(59, 70);
            lblketqua.Multiline = true;
            lblketqua.Name = "lblketqua";
            lblketqua.Size = new Size(380, 44);
            lblketqua.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 250);
            Controls.Add(lblketqua);
            Controls.Add(lblkq);
            Controls.Add(btnMax);
            Controls.Add(btnMin);
            Controls.Add(btnTBMang);
            Controls.Add(btnUCLN);
            Controls.Add(btnDemSoChan);
            Controls.Add(btnDemSoLe);
            Controls.Add(btnSNT);
            Controls.Add(btnSHH);
            Controls.Add(btnSum);
            Controls.Add(btnSXTang);
            Controls.Add(btnSXGiam);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnIn);
            Controls.Add(txtNhap);
            Controls.Add(btnNhap);
            Name = "Form1";
            Text = "Mảng số nguyên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnNhap;
        private TextBox txtNhap;
        private Button btnIn;
        private Button btnXoa;
        private Button btnThoat;
        private Button btnSXGiam;
        private Button btnSXTang;
        private Button btnSum;
        private Button btnSHH;
        private Button btnSNT;
        private Button btnDemSoLe;
        private Button btnDemSoChan;
        private Button btnUCLN;
        private Button btnTBMang;
        private Button btnMin;
        private Button btnMax;
        private Label lblkq;
        private TextBox lblketqua;
    }
}
