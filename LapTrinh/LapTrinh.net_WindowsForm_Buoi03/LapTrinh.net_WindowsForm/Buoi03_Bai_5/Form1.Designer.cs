namespace Buoi03_Bai_5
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
            label2 = new Label();
            txtN = new TextBox();
            txtM = new TextBox();
            groupBox1 = new GroupBox();
            rdo1 = new RadioButton();
            rdo2 = new RadioButton();
            label1 = new Label();
            label3 = new Label();
            txtKetQua = new TextBox();
            btnTinh = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(211, 66);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "nhap m:";
            // 
            // txtN
            // 
            txtN.Location = new Point(264, 36);
            txtN.Name = "txtN";
            txtN.Size = new Size(100, 23);
            txtN.TabIndex = 2;
            // 
            // txtM
            // 
            txtM.Location = new Point(264, 66);
            txtM.Name = "txtM";
            txtM.Size = new Size(100, 23);
            txtM.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdo1);
            groupBox1.Controls.Add(rdo2);
            groupBox1.Location = new Point(390, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(222, 100);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "chon";
            // 
            // rdo1
            // 
            rdo1.AutoSize = true;
            rdo1.Location = new Point(25, 22);
            rdo1.Name = "rdo1";
            rdo1.Size = new Size(157, 19);
            rdo1.TabIndex = 0;
            rdo1.TabStop = true;
            rdo1.Text = "cac uoc so chung m va n";
            rdo1.UseVisualStyleBackColor = true;
            // 
            // rdo2
            // 
            rdo2.AutoSize = true;
            rdo2.Location = new Point(25, 47);
            rdo2.Name = "rdo2";
            rdo2.Size = new Size(183, 19);
            rdo2.TabIndex = 1;
            rdo2.TabStop = true;
            rdo2.Text = "uoc so chung lon nhat m va n";
            rdo2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(211, 36);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 0;
            label1.Text = "nhap n:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(211, 125);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 5;
            label3.Text = "ket qua la:";
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(229, 143);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.Size = new Size(317, 23);
            txtKetQua.TabIndex = 6;
            // 
            // btnTinh
            // 
            btnTinh.Location = new Point(206, 181);
            btnTinh.Name = "btnTinh";
            btnTinh.Size = new Size(75, 23);
            btnTinh.TabIndex = 7;
            btnTinh.Text = "Tinh";
            btnTinh.UseVisualStyleBackColor = true;
            btnTinh.Click += btnTinh_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(298, 181);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(390, 181);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 9;
            btnThoat.Text = "Thoat";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnTinh);
            Controls.Add(txtKetQua);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(txtM);
            Controls.Add(txtN);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "lenh lap";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private TextBox txtN;
        private TextBox txtM;
        private GroupBox groupBox1;
        private RadioButton rdo1;
        private RadioButton rdo2;
        private Label label1;
        private Label label3;
        private TextBox txtKetQua;
        private Button btnTinh;
        private Button btnXoa;
        private Button btnThoat;
    }
}
