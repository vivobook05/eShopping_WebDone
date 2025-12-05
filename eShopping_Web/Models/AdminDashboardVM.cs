using System.Collections.Generic;

namespace eShopping_Web.Models
{
    public class AdminDashboardVM
    {
        // Tổng quan
        public int TongSanPham { get; set; }
        public int TongDonHang { get; set; }
        public int TongKhachHang { get; set; }
        public decimal TongDoanhThu { get; set; }

        // Trạng thái đơn
        public int DonMoi { get; set; }
        public int DonDaXacNhan { get; set; }
        public int DonDangGiao { get; set; }
        public int DonHoanThanh { get; set; }
        public int DonDaHuy { get; set; }

        // Top 5 SP bán chạy
        public List<TopSanPhamVM> TopSanPham { get; set; }

        // Doanh thu 6 tháng
        public List<string> SixMonthLabels { get; set; }
        public List<decimal> SixMonthRevenue { get; set; }
        public List<ThongKeThangVM> ThongKeThang { get; set; }

        // Sản phẩm sắp hết hàng
        public List<SanPham> SapHetHang { get; set; }

        // Thống kê theo ngày
        public List<string> NgayLabels { get; set; }
        public List<decimal> NgayDoanhThu { get; set; }
        public List<int> NgaySoDon { get; set; }
    }
}
