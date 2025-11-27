namespace Buoi03_Bai_3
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
            lstWeb = new ListBox();
            label1 = new Label();
            btnOk = new Button();
            btnReset = new Button();
            txtKetQua = new ListBox();
            SuspendLayout();
            // 
            // lstWeb
            // 
            lstWeb.FormattingEnabled = true;
            lstWeb.ItemHeight = 15;
            lstWeb.Items.AddRange(new object[] { "tuoi tre", "thanh nien", "vnexpress", "dan tri" });
            lstWeb.Location = new Point(80, 53);
            lstWeb.Name = "lstWeb";
            lstWeb.Size = new Size(120, 94);
            lstWeb.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(96, 35);
            label1.Name = "label1";
            label1.Size = new Size(91, 15);
            label1.TabIndex = 1;
            label1.Text = "Lien ket website";
            // 
            // btnOk
            // 
            btnOk.Location = new Point(79, 160);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 2;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(173, 160);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 3;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // txtKetQua
            // 
            txtKetQua.FormattingEnabled = true;
            txtKetQua.ItemHeight = 15;
            txtKetQua.Location = new Point(305, 53);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.Size = new Size(120, 94);
            txtKetQua.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtKetQua);
            Controls.Add(btnReset);
            Controls.Add(btnOk);
            Controls.Add(label1);
            Controls.Add(lstWeb);
            Name = "Form1";
            Text = "Form web link";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstWeb;
        private Label label1;
        private Button btnOk;
        private Button btnReset;
        private ListBox txtKetQua;
    }
}
