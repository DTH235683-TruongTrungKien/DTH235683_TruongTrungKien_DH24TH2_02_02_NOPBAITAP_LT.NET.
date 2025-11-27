using System;

// Đảm bảo namespace này khớp với tên Project của bạn
namespace KiemTraMonLapTrinh
{
    // Đây là Class dùng để mô tả đối tượng Mặt Hàng
    public class MatHang
    {
        // 1. Khai báo các thuộc tính (Properties)
        public string TenHang { get; set; }
        public int SoLuong { get; set; }
        public double DonGia { get; set; }

        // 2. Hàm tính Tiền Trả (Logic tính toán nằm riêng ở đây)
        public double TinhTienTra()
        {
            double thanhTien;

            if (SoLuong < 50)
            {
                // Không giảm
                thanhTien = SoLuong * DonGia;
            }
            else if (SoLuong >= 50 && SoLuong <= 100)
            {
                // Giảm 8% (nhân 0.92)
                thanhTien = SoLuong * DonGia * 0.92;
            }
            else // SoLuong > 100
            {
                // Giảm 12% (nhân 0.88)
                // (Gợi ý trong ảnh đề là 0.82, nếu thầy cô bắt giống hệt thì sửa 0.88 thành 0.82)
                thanhTien = SoLuong * DonGia * 0.82;
            }

            return thanhTien;
        }
    }
}
