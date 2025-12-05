using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class TrangChuController : Controller
    {
        private e_Shopping_DBEntities1 db = new e_Shopping_DBEntities1();

        // GET: /TrangChu
        // 1. Thêm tham số 'id' để biết người dùng đang chọn nhóm nào (có thể null)
        public ActionResult Index(int? id)
        {
            // 2. LẤY DANH SÁCH NHÓM SẢN PHẨM (Để hiển thị các nút bấm lọc)
            // Lưu ý: Phải có dòng này thì ViewBag.NhomSanPham bên View mới có dữ liệu
            ViewBag.NhomSanPham = db.NhomSanPham.OrderBy(n => n.TenNhom).ToList();

            // 3. Gửi ID đang chọn sang View (để tô màu nút Active)
            ViewBag.ActiveId = id;

            // 4. XỬ LÝ LỌC SẢN PHẨM
            if (id == null)
            {
                // ==> TRƯỜNG HỢP: Chọn "Tất cả" (hoặc mới vào trang)
                // Lấy tất cả sản phẩm, sắp xếp mới nhất lên đầu (theo MaSP giảm dần)
                var sanPhamMoi = db.SanPham
                                   .OrderByDescending(p => p.MaSP)
                                   .ToList();

                return View(sanPhamMoi);
            }
            else
            {
                // ==> TRƯỜNG HỢP: Chọn một nhóm cụ thể
                // Chỉ lấy sản phẩm có MaNhom bằng với id được gửi lên
                var sanPhamTheoNhom = db.SanPham
                                        .Where(p => p.MaNhom == id)
                                        .OrderByDescending(p => p.MaSP)
                                        .ToList();

                return View(sanPhamTheoNhom);
            }
        }

        // Partial: Menu nhóm (Giữ nguyên nếu bạn dùng ở chỗ khác, còn ở Trang chủ ta đã dùng ViewBag rồi)
        public PartialViewResult MenuNhom()
        {
            var dsNhom = db.NhomSanPham
                           .OrderBy(n => n.TenNhom)
                           .ToList();

            return PartialView("_MenuNhom", dsNhom);
        }
    }
}