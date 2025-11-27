using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Buoi05_Bai_5._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 🔹 Hàm kiểm tra số nguyên tố
        bool LaSoNguyenTo(int n)
        {
            if (n < 2)
                return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0)
                    return false;
            return true;
        }

        // 🔹 Hàm tìm các số nguyên tố nhỏ hơn n
        List<int> CacSoNguyenToNhoHon(int n)
        {
            List<int> list = new List<int>();
            for (int i = 2; i < n; i++)
                if (LaSoNguyenTo(i))
                    list.Add(i);
            return list;
        }

        // 🔹 Khi người dùng nhập N
        private void txtN_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtN.Text, out int n))
            {
                if (LaSoNguyenTo(n))
                    txtN1.Text = $"{n} là số nguyên tố";
                else
                    txtN1.Text = $"{n} không phải là số nguyên tố";

                List<int> ds = CacSoNguyenToNhoHon(n);
                txtN2.Text = string.Join(" ", ds);
            }
            else
            {
                txtN1.Clear();
                txtN2.Clear();
            }
        }

        // 🔹 Nút Làm lại
        private void btnLamLai_Click(object sender, EventArgs e)
        {
            txtN.Clear();
            txtN1.Clear();
            txtN2.Clear();
            txtN.Focus();
        }

        // 🔹 Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
