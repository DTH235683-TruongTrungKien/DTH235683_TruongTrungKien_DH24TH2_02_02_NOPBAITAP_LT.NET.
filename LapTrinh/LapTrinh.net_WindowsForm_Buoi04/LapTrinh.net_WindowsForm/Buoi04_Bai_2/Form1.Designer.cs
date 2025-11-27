namespace Buoi04_Bai_2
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
            txtNhap = new TextBox();
            btntaomang = new Button();
            btninmang = new Button();
            btnthoat = new Button();
            lblKetqua = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(116, 37);
            label1.Name = "label1";
            label1.Size = new Size(132, 15);
            label1.TabIndex = 0;
            label1.Text = "Nhap so phan tu mang:";
            // 
            // txtNhap
            // 
            txtNhap.Location = new Point(253, 37);
            txtNhap.Name = "txtNhap";
            txtNhap.Size = new Size(100, 23);
            txtNhap.TabIndex = 1;
            // 
            // btntaomang
            // 
            btntaomang.Location = new Point(387, 35);
            btntaomang.Name = "btntaomang";
            btntaomang.Size = new Size(139, 23);
            btntaomang.TabIndex = 2;
            btntaomang.Text = "tao mang random";
            btntaomang.UseVisualStyleBackColor = true;
            btntaomang.Click += btntaomang_Click;
            // 
            // btninmang
            // 
            btninmang.Location = new Point(173, 135);
            btninmang.Name = "btninmang";
            btninmang.Size = new Size(75, 23);
            btninmang.TabIndex = 3;
            btninmang.Text = "In mang";
            btninmang.UseVisualStyleBackColor = true;
            btninmang.Click += btninmang_Click;
            // 
            // btnthoat
            // 
            btnthoat.Location = new Point(278, 135);
            btnthoat.Name = "btnthoat";
            btnthoat.Size = new Size(75, 23);
            btnthoat.TabIndex = 4;
            btnthoat.Text = "thoat";
            btnthoat.UseVisualStyleBackColor = true;
            // 
            // lblKetqua
            // 
            lblKetqua.Location = new Point(151, 66);
            lblKetqua.Multiline = true;
            lblKetqua.Name = "lblKetqua";
            lblKetqua.Size = new Size(375, 52);
            lblKetqua.TabIndex = 5;
            lblKetqua.TextChanged += lblKetqua_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblKetqua);
            Controls.Add(btnthoat);
            Controls.Add(btninmang);
            Controls.Add(btntaomang);
            Controls.Add(txtNhap);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNhap;
        private Button btntaomang;
        private Button btninmang;
        private Button btnthoat;
        private TextBox lblKetqua;
    }
}
