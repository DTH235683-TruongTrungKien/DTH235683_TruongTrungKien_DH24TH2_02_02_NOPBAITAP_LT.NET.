namespace Buoi03_Bai_9
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void btnHienThongTin_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoten.Text;
            string gioiTinh = "";
            string tinhTrang = "";
            string ngaySinh = dtpNgaysinh.Value.ToShortDateString();
            string diaChi = txtDiachi.Text;
            string dienThoai = txtDienThoai.Text;
            string email = txtemails.Text;
            if (rdoNam.Checked)
            {
                gioiTinh = "Nam";
            }
            else if (rdoNu.Checked)
            {
                gioiTinh = "Nữ";
            }
            else
            {
                gioiTinh = "Khác";
            }
            if (rdodihoc.Checked)
                tinhTrang = "Đi học";
            else if (rdodilam.Checked)
                tinhTrang = "Đi làm";
            else
                tinhTrang = "Chưa chọn";
            string ThongTin =
                $"Họ tên: {hoTen}\n" +
                $"Giới tính: {gioiTinh}\n" +
                $"Ngày sinh: {ngaySinh}\n" +
                $"Địa chỉ: {diaChi}\n" +
                $"Điện thoại: {dienThoai}\n" +
                $"Email: {email}\n" +
                $"Tình trạng: {tinhTrang}";

            MessageBox.Show(ThongTin, "Thông tin cá nhân");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn thoát không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
                this.Close();
        }
    }
}
    



