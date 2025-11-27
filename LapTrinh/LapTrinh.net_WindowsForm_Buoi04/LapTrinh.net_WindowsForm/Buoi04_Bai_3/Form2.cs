using System;
using System.Linq;
using System.Windows.Forms;

namespace Buoi04_Bai_3
{
    public partial class Form2 : Form
    {
        int[] b;

        public Form2(int[] a)
        {
            InitializeComponent();
            b = new int[a.Length];
            Array.Copy(a, b, a.Length);
            lblKQ.Text = "Tổng mảng = " + b.Sum();
        }
    }
}



