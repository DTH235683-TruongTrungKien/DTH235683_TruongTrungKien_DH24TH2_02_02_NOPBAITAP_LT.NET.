using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Buoi04_Bai_1
{
    public partial class Form1 : Form
    {
        // Tạo danh sách để lưu mảng số nguyên
        List<int> mang = new List<int>();

        public Form1()
        {
            InitializeComponent();
        }

        // ===== NÚT NHẬP =====
        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                int so = int.Parse(txtNhap.Text);
                mang.Add(so);
                lblketqua.Text = "Đã nhập: " + string.Join(", ", mang);
                txtNhap.Clear();
                txtNhap.Focus();
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
            }
        }

        // ===== NÚT IN MẢNG =====
        private void btnIn_Click(object sender, EventArgs e)
        {
            lblketqua.Text = "Mảng hiện tại: " + string.Join(", ", mang);
        }

        // ===== NÚT SẮP XẾP TĂNG =====
        private void btnSXTang_Click(object sender, EventArgs e)
        {
            mang.Sort();
            lblketqua.Text = "Mảng tăng dần: " + string.Join(", ", mang);
        }

        // ===== NÚT SẮP XẾP GIẢM =====
        private void btnSXGiam_Click(object sender, EventArgs e)
        {
            mang.Sort();
            mang.Reverse();
            lblketqua.Text = "Mảng giảm dần: " + string.Join(", ", mang);
        }

        // ===== NÚT TỔNG =====
        private void btnSum_Click(object sender, EventArgs e)
        {
            if (mang.Count == 0)
                lblketqua.Text = "Mảng rỗng!";
            else
                lblketqua.Text = "Tổng mảng = " + mang.Sum();
        }

        // ===== NÚT ĐẾM SỐ CHẴN =====
        private void btnDemSoChan_Click(object sender, EventArgs e)
        {
            int dem = mang.Count(x => x % 2 == 0);
            lblketqua.Text = "Số lượng số chẵn = " + dem;
        }

        // ===== NÚT ĐẾM SỐ LẺ =====
        private void btnDemSoLe_Click(object sender, EventArgs e)
        {
            int dem = mang.Count(x => x % 2 != 0);
            lblketqua.Text = "Số lượng số lẻ = " + dem;
        }

        // ===== NÚT SỐ NGUYÊN TỐ =====
        private void btnSNT_Click(object sender, EventArgs e)
        {
            var snt = mang.Where(IsPrime).ToList();
            lblketqua.Text = "Các số nguyên tố: " + (snt.Count > 0 ? string.Join(", ", snt) : "Không có");
        }

        // ===== NÚT SỐ HOÀN HẢO =====
        private void btnSHH_Click(object sender, EventArgs e)
        {
            var shh = mang.Where(IsPerfect).ToList();
            lblketqua.Text = "Các số hoàn hảo: " + (shh.Count > 0 ? string.Join(", ", shh) : "Không có");
        }

        // ===== NÚT TRUNG BÌNH =====
        private void btnTBMang_Click(object sender, EventArgs e)
        {
            if (mang.Count > 0)
                lblketqua.Text = "Trung bình mảng = " + mang.Average().ToString("0.##");
            else
                lblketqua.Text = "Mảng rỗng!";
        }

        // ===== NÚT MIN =====
        private void btnMin_Click(object sender, EventArgs e)
        {
            if (mang.Count > 0)
                lblketqua.Text = "Số nhỏ nhất = " + mang.Min();
            else
                lblketqua.Text = "Mảng rỗng!";
        }

        // ===== NÚT MAX =====
        private void btnMax_Click(object sender, EventArgs e)
        {
            if (mang.Count > 0)
                lblketqua.Text = "Số lớn nhất = " + mang.Max();
            else
                lblketqua.Text = "Mảng rỗng!";
        }

        // ===== NÚT UCLN =====
        private void btnUCLN_Click(object sender, EventArgs e)
        {
            if (mang.Count < 2)
            {
                lblketqua.Text = "Cần ít nhất 2 phần tử để tính UCLN.";
                return;
            }

            int a = mang[0];
            int b = mang[1];
            lblketqua.Text = $"UCLN({a}, {b}) = {UCLN(a, b)}";
        }

        // ===== NÚT XÓA =====
        private void btnXoa_Click(object sender, EventArgs e)
        {
            mang.Clear();
            lblketqua.Text = "Đã xóa toàn bộ mảng.";
        }

        // ===== NÚT THOÁT =====
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ===== HÀM PHỤ =====
        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }

        private bool IsPerfect(int n)
        {
            if (n < 2) return false;
            int tong = 1;
            for (int i = 2; i <= n / 2; i++)
                if (n % i == 0) tong += i;
            return tong == n;
        }

        private int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = a % b;
                a = b;
                b = temp;
            }
            return Math.Abs(a);
        }
    }
}
