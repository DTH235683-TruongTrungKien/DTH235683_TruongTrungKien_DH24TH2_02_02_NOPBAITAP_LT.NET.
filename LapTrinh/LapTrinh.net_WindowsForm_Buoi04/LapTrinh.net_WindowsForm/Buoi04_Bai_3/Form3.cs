using System;
using System.Linq;
using System.Windows.Forms;

namespace Buoi04_Bai_3
{
    public partial class Form3 : Form
    {
        int[] c;

        public Form3(int[] a)
        {
            InitializeComponent();
            c = new int[a.Length];
            Array.Copy(a, c, a.Length);
            int max = c.Max();
            lblKQ.Text = "Số lớn nhất trong mảng là: " + max;
        }
    }
}
