namespace Buoi03_Bai_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKetQua_Click(object sender, EventArgs e)
        {
            if (this.txtHoTen.Text == "")
            {
                MessageBox.Show("Nhập vào họ tên", "Thông báo"); this.txtHoTen.Focus();
            }
            else
            {
                string hoten = this.txtHoTen.Text;
                if (this.rdothuong.Checked == true)
                {
                    this.txtKetQua.Text = hoten.ToLower();
                }
                if (this.rdohoa.Checked == true)
                {
                    this.txtKetQua.Text = hoten.ToUpper();
                }
            }
            if (this.txtHoTen.Text == "")
            {
                MessageBox.Show("Nhập vào họ tên", "Thông báo"); this.txtHoTen.Focus();
            }
            else
            {
                string hoten = this.txtHoTen.Text;
                if (this.rdothuong.Checked == true)
                {
                    this.txtKetQua.Text = hoten.ToLower();
                }
                if (this.rdohoa.Checked == true)
                {
                    this.txtKetQua.Text = hoten.ToUpper();
                }
            }
        }
    }
}
