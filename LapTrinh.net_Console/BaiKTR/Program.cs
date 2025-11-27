using System;
using System.Text;

// Đảm bảo namespace này khớp với tên Project của bạn
namespace KiemTraMonLapTrinh
{
    class Program
    {
        static void Main(string[] args)
        {
            // Cài đặt để Console hiển thị tiếng Việt có dấu
            Console.OutputEncoding = Encoding.UTF8;

            // 1. Khởi tạo đối tượng từ Class MatHang
            MatHang mh = new MatHang();

            // Biến tạm để kiểm tra nhập liệu
            string input;
            int soLuongTam;
            double donGiaTam;

            // 2. Nhập thông tin
            Console.WriteLine("--- NHẬP THÔNG TIN MẶT HÀNG ---");

            Console.Write("Nhập tên hàng: ");
            mh.TenHang = Console.ReadLine();

            // Vòng lặp bắt lỗi nhập Số Lượng (chỉ chấp nhận số)
            while (true)
            {
                Console.Write("Nhập số lượng: ");
                input = Console.ReadLine();
                if (int.TryParse(input, out soLuongTam) && soLuongTam > 0)
                {
                    mh.SoLuong = soLuongTam; // Gán giá trị nếu nhập đúng
                    break; // Thoát khỏi vòng lặp
                }
                else
                {
                    Console.WriteLine("Lỗi: Vui lòng nhập SỐ LƯỢNG là một con số > 0.");
                }
            }

            // Vòng lặp bắt lỗi nhập Đơn Giá (chỉ chấp nhận số)
            while (true)
            {
                Console.Write("Nhập đơn giá: ");
                input = Console.ReadLine();
                if (double.TryParse(input, out donGiaTam) && donGiaTam > 0)
                {
                    mh.DonGia = donGiaTam; // Gán giá trị nếu nhập đúng
                    break; // Thoát khỏi vòng lặp
                }
                else
                {
                    Console.WriteLine("Lỗi: Vui lòng nhập ĐƠN GIÁ là một con số > 0.");
                }
            }

            // 3. Gọi hàm tính toán và Xuất kết quả
            double tienPhaiTra = mh.TinhTienTra();

            Console.WriteLine("\n--- HÓA ĐƠN THANH TOÁN ---");
            Console.WriteLine("Mặt hàng: {0}", mh.TenHang);
            Console.WriteLine("Số lượng: {0}", mh.SoLuong);
            // {0:N0} để định dạng số có dấu phẩy hàng nghìn
            Console.WriteLine("Đơn giá : {0:N0} VNĐ", mh.DonGia);
            Console.WriteLine("--------------------------");
            Console.WriteLine("TỔNG TIỀN TRẢ: {0:N0} VNĐ", tienPhaiTra);

            // Dừng màn hình để xem kết quả
            Console.WriteLine("\nBấm phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
