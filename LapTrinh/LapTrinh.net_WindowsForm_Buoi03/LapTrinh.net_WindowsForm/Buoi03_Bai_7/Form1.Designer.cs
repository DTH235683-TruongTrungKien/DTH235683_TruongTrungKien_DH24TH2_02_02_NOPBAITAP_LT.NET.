namespace Buoi03_Bai_7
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
            txtB = new TextBox();
            txtA = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            txtKetQua = new TextBox();
            menuStrip1 = new MenuStrip();
            tinhToanToolStripMenuItem = new ToolStripMenuItem();
            tongToolStripMenuItem = new ToolStripMenuItem();
            hieuToolStripMenuItem = new ToolStripMenuItem();
            tichToolStripMenuItem = new ToolStripMenuItem();
            thuongToolStripMenuItem = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(252, 51);
            label1.Name = "label1";
            label1.Size = new Size(130, 15);
            label1.TabIndex = 0;
            label1.Text = "PHEP TOAN DON GIAN";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtB);
            groupBox1.Controls.Add(txtA);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(243, 89);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thong tin:";
            // 
            // txtB
            // 
            txtB.Location = new Point(80, 43);
            txtB.Name = "txtB";
            txtB.Size = new Size(100, 23);
            txtB.TabIndex = 3;
            // 
            // txtA
            // 
            txtA.Location = new Point(80, 19);
            txtA.Name = "txtA";
            txtA.Size = new Size(100, 23);
            txtA.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 51);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 1;
            label3.Text = "Nhap b:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 21);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 0;
            label2.Text = "Nhap a:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(261, 207);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 2;
            label4.Text = "ket qua:";
            // 
            // txtKetQua
            // 
            txtKetQua.Location = new Point(316, 199);
            txtKetQua.Name = "txtKetQua";
            txtKetQua.Size = new Size(100, 23);
            txtKetQua.TabIndex = 3;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { tinhToanToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "Tinh toan";
            // 
            // tinhToanToolStripMenuItem
            // 
            tinhToanToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tongToolStripMenuItem, hieuToolStripMenuItem, tichToolStripMenuItem, thuongToolStripMenuItem });
            tinhToanToolStripMenuItem.Name = "tinhToanToolStripMenuItem";
            tinhToanToolStripMenuItem.Size = new Size(70, 20);
            tinhToanToolStripMenuItem.Text = "Tinh Toan";
            // 
            // tongToolStripMenuItem
            // 
            tongToolStripMenuItem.Name = "tongToolStripMenuItem";
            tongToolStripMenuItem.Size = new Size(180, 22);
            tongToolStripMenuItem.Text = "Tong";
            tongToolStripMenuItem.Click += tongToolStripMenuItem_Click;
            // 
            // hieuToolStripMenuItem
            // 
            hieuToolStripMenuItem.Name = "hieuToolStripMenuItem";
            hieuToolStripMenuItem.Size = new Size(180, 22);
            hieuToolStripMenuItem.Text = "Hieu";
            hieuToolStripMenuItem.Click += hieuToolStripMenuItem_Click;
            // 
            // tichToolStripMenuItem
            // 
            tichToolStripMenuItem.Name = "tichToolStripMenuItem";
            tichToolStripMenuItem.Size = new Size(180, 22);
            tichToolStripMenuItem.Text = "Tich";
            tichToolStripMenuItem.Click += tichToolStripMenuItem_Click;
            // 
            // thuongToolStripMenuItem
            // 
            thuongToolStripMenuItem.Name = "thuongToolStripMenuItem";
            thuongToolStripMenuItem.Size = new Size(180, 22);
            thuongToolStripMenuItem.Text = "Thuong";
            thuongToolStripMenuItem.Click += thuongToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtKetQua);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Bai 3.7";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtB;
        private TextBox txtA;
        private Label label3;
        private Label label2;
        private Label label4;
        private TextBox txtKetQua;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tinhToanToolStripMenuItem;
        private ToolStripMenuItem tongToolStripMenuItem;
        private ToolStripMenuItem hieuToolStripMenuItem;
        private ToolStripMenuItem tichToolStripMenuItem;
        private ToolStripMenuItem thuongToolStripMenuItem;
    }
}
