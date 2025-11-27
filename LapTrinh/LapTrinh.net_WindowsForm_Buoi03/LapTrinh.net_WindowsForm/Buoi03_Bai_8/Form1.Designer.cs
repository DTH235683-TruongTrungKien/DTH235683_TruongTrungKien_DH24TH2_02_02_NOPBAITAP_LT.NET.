namespace Buoi03_Bai_8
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
            cboHoTen = new ComboBox();
            btnHienLoIChao = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(175, 92);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Ho ten:";
            // 
            // cboHoTen
            // 
            cboHoTen.FormattingEnabled = true;
            cboHoTen.Items.AddRange(new object[] { "Ta Nguyen Thanh Tin", "Tran Quang Toan", "Nguyen Hoang Uy", "Thai Vinh Nghi" });
            cboHoTen.Location = new Point(227, 88);
            cboHoTen.Name = "cboHoTen";
            cboHoTen.Size = new Size(121, 23);
            cboHoTen.TabIndex = 1;
            // 
            // btnHienLoIChao
            // 
            btnHienLoIChao.Location = new Point(216, 127);
            btnHienLoIChao.Name = "btnHienLoIChao";
            btnHienLoIChao.Size = new Size(98, 23);
            btnHienLoIChao.TabIndex = 2;
            btnHienLoIChao.Text = "Hien Loi Chao";
            btnHienLoIChao.UseVisualStyleBackColor = true;
            btnHienLoIChao.Click += btnHienLoIChao_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHienLoIChao);
            Controls.Add(cboHoTen);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Bai 3.8";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboHoTen;
        private Button btnHienLoIChao;
    }
}
