namespace Buoi04_Bai_3
{
    partial class Form1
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

        private void InitializeComponent()
        {
            txtNhap = new TextBox();
            btnTaomang = new Button();
            btnSum = new Button();
            btnMax = new Button();
            btnThoat = new Button();
            lblKetqua = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtNhap
            // 
            txtNhap.Location = new Point(300, 50);
            txtNhap.Name = "txtNhap";
            txtNhap.Size = new Size(100, 23);
            txtNhap.TabIndex = 0;
            // 
            // btnTaomang
            // 
            btnTaomang.Location = new Point(420, 50);
            btnTaomang.Name = "btnTaomang";
            btnTaomang.Size = new Size(120, 23);
            btnTaomang.TabIndex = 1;
            btnTaomang.Text = "Tạo mảng Random";
            btnTaomang.UseVisualStyleBackColor = true;
            btnTaomang.Click += btnTaoMang_Click;
            // 
            // btnSum
            // 
            btnSum.Enabled = false;
            btnSum.Location = new Point(300, 100);
            btnSum.Name = "btnSum";
            btnSum.Size = new Size(100, 23);
            btnSum.TabIndex = 2;
            btnSum.Text = "Tổng mảng";
            btnSum.UseVisualStyleBackColor = true;
            btnSum.Click += btnSum_Click;
            // 
            // btnMax
            // 
            btnMax.Enabled = false;
            btnMax.Location = new Point(420, 100);
            btnMax.Name = "btnMax";
            btnMax.Size = new Size(100, 23);
            btnMax.TabIndex = 3;
            btnMax.Text = "Số lớn nhất";
            btnMax.UseVisualStyleBackColor = true;
            btnMax.Click += btnMax_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(540, 100);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 4;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblKetqua
            // 
            lblKetqua.Location = new Point(300, 150);
            lblKetqua.Multiline = true;
            lblKetqua.Name = "lblKetqua";
            lblKetqua.Size = new Size(315, 80);
            lblKetqua.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(144, 53);
            label1.Name = "label1";
            label1.Size = new Size(132, 15);
            label1.TabIndex = 6;
            label1.Text = "Nhập số phần tử mảng:";
            // 
            // Form1
            // 
            ClientSize = new Size(800, 300);
            Controls.Add(label1);
            Controls.Add(lblKetqua);
            Controls.Add(btnThoat);
            Controls.Add(btnMax);
            Controls.Add(btnSum);
            Controls.Add(btnTaomang);
            Controls.Add(txtNhap);
            Name = "Form1";
            Text = "Bài 3 - Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtNhap;
        private System.Windows.Forms.Button btnTaomang;
        private System.Windows.Forms.Button btnSum;
        private System.Windows.Forms.Button btnMax;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.TextBox lblKetqua;
        private System.Windows.Forms.Label label1;
    }
}
