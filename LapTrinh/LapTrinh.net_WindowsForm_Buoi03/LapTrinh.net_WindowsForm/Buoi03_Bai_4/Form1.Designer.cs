namespace Buoi03_Bai_4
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
            txtHoTen = new TextBox();
            groupBox1 = new GroupBox();
            rdothuong = new RadioButton();
            rdohoa = new RadioButton();
            btnXoa = new Button();
            btnThoat = new Button();
            btnKetQua = new Button();
            txtKetQua = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(151, 49);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 0;
            label1.Text = "Nhap ho ten:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(233, 46);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(100, 23);
            txtHoTen.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdohoa);
            groupBox1.Controls.Add(rdothuong);
            groupBox1.Location = new Point(175, 90);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chon kieu chu";
            // 
            // rdothuong
            // 
            rdothuong.AutoSize = true;
            rdothuong.Location = new Point(20, 22);
            rdothuong.Name = "rdothuong";
            rdothuong.Size = new Size(87, 19);
            rdothuong.TabIndex = 0;
            rdothuong.TabStop = true;
            rdothuong.Text = "chu thuong";
            rdothuong.UseVisualStyleBackColor = true;
            // 
            // rdohoa
            // 
            rdohoa.AutoSize = true;
            rdohoa.Location = new Point(20, 47);
            rdohoa.Name = "rdohoa";
            rdohoa.Size = new Size(68, 19);
            rdohoa.TabIndex = 1;
            rdohoa.TabStop = true;
            rdohoa.Text = "chu hoa";
            rdohoa.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(399, 101);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xoa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(399, 148);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 4;
            btnThoat.Text = "Thoat";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnKetQua
            // 
            btnKetQua.Location = new Point(219, 197);
            btnKetQua.Name = "btnKetQua";
            btnKetQua.Size = new Size(75, 23);
            btnKetQua.TabIndex = 5;
            btnKetQua.Text = "ket qua:";
            btnKetQua.UseVisualStyleBackColor = true;
            btnKetQua.Click += btnKetQua_Click;
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(317, 198);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.Size = new Size(100, 23);
            txtKetQua.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtKetQua);
            Controls.Add(btnKetQua);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(groupBox1);
            Controls.Add(txtHoTen);
            Controls.Add(label1);
            Name = "Form1";
            Text = "doi kieu chu";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtHoTen;
        private GroupBox groupBox1;
        private RadioButton rdohoa;
        private RadioButton rdothuong;
        private Button btnXoa;
        private Button btnThoat;
        private Button btnKetQua;
        private TextBox txtKetQua;
    }
}
