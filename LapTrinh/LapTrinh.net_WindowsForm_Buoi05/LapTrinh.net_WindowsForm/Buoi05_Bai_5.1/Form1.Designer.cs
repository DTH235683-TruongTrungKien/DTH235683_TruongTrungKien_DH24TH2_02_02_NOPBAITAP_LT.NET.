namespace Buoi05_Bai_5._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblNhapN = new System.Windows.Forms.Label();
            this.lblKQ1 = new System.Windows.Forms.Label();
            this.lblKQ2 = new System.Windows.Forms.Label();
            this.txtN = new System.Windows.Forms.TextBox();
            this.txtN1 = new System.Windows.Forms.TextBox();
            this.txtN2 = new System.Windows.Forms.TextBox();
            this.btnLamLai = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(90, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(270, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "KIỂM TRA VÀ TÌM SNT";
            // 
            // lblNhapN
            // 
            this.lblNhapN.AutoSize = true;
            this.lblNhapN.Location = new System.Drawing.Point(40, 80);
            this.lblNhapN.Name = "lblNhapN";
            this.lblNhapN.Size = new System.Drawing.Size(63, 20);
            this.lblNhapN.TabIndex = 1;
            this.lblNhapN.Text = "Nhập N:";
            // 
            // lblKQ1
            // 
            this.lblKQ1.AutoSize = true;
            this.lblKQ1.Location = new System.Drawing.Point(40, 130);
            this.lblKQ1.Name = "lblKQ1";
            this.lblKQ1.Size = new System.Drawing.Size(105, 20);
            this.lblKQ1.TabIndex = 2;
            this.lblKQ1.Text = "Kiểm tra SNT:";
            // 
            // lblKQ2
            // 
            this.lblKQ2.AutoSize = true;
            this.lblKQ2.Location = new System.Drawing.Point(40, 180);
            this.lblKQ2.Name = "lblKQ2";
            this.lblKQ2.Size = new System.Drawing.Size(178, 20);
            this.lblKQ2.TabIndex = 3;
            this.lblKQ2.Text = "Tìm SNT nhỏ hơn số N:";
            // 
            // txtN
            // 
            this.txtN.Location = new System.Drawing.Point(230, 77);
            this.txtN.Name = "txtN";
            this.txtN.Size = new System.Drawing.Size(150, 27);
            this.txtN.TabIndex = 4;
            this.txtN.TextChanged += new System.EventHandler(this.txtN_TextChanged);
            // 
            // txtN1
            // 
            this.txtN1.Location = new System.Drawing.Point(230, 127);
            this.txtN1.Name = "txtN1";
            this.txtN1.ReadOnly = true;
            this.txtN1.Size = new System.Drawing.Size(250, 27);
            this.txtN1.TabIndex = 5;
            // 
            // txtN2
            // 
            this.txtN2.Location = new System.Drawing.Point(230, 177);
            this.txtN2.Name = "txtN2";
            this.txtN2.ReadOnly = true;
            this.txtN2.Size = new System.Drawing.Size(250, 27);
            this.txtN2.TabIndex = 6;
            // 
            // btnLamLai
            // 
            this.btnLamLai.Location = new System.Drawing.Point(120, 240);
            this.btnLamLai.Name = "btnLamLai";
            this.btnLamLai.Size = new System.Drawing.Size(100, 35);
            this.btnLamLai.TabIndex = 7;
            this.btnLamLai.Text = "Làm lại";
            this.btnLamLai.UseVisualStyleBackColor = true;
            this.btnLamLai.Click += new System.EventHandler(this.btnLamLai_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(270, 240);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 35);
            this.btnThoat.TabIndex = 8;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 320);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLamLai);
            this.Controls.Add(this.txtN2);
            this.Controls.Add(this.txtN1);
            this.Controls.Add(this.txtN);
            this.Controls.Add(this.lblKQ2);
            this.Controls.Add(this.lblKQ1);
            this.Controls.Add(this.lblNhapN);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Bài 5.1 - Kiểm Tra và Tìm SNT";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNhapN;
        private System.Windows.Forms.Label lblKQ1;
        private System.Windows.Forms.Label lblKQ2;
        private System.Windows.Forms.TextBox txtN;
        private System.Windows.Forms.TextBox txtN1;
        private System.Windows.Forms.TextBox txtN2;
        private System.Windows.Forms.Button btnLamLai;
        private System.Windows.Forms.Button btnThoat;
    }
}
