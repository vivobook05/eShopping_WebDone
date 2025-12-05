using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class SanPhamController : Controller
    {
        // Khởi tạo DbContext sinh từ EDMX
        private e_Shopping_DBEntities1 db = new e_Shopping_DBEntities1();

        // HIỂN THỊ DANH SÁCH SẢN PHẨM
   
        public ActionResult DanhSach(int? maNhom)
        {
            var data = db.SanPham.AsQueryable();

            if (maNhom.HasValue)
                data = data.Where(sp => sp.MaNhom == maNhom.Value);

            return View(data.ToList());
        }


        // HIỂN THỊ CHI TIẾT SẢN PHẨM

        public ActionResult ChiTiet(int id)
        {
            var sp = db.SanPham.Find(id);
            if (sp == null)
                return HttpNotFound();

            // Ảnh phụ (đầy đủ model)
            ViewBag.AnhPhu = db.SanPhamHinhAnh
                               .Where(x => x.MaSP == id)
                               .ToList();

            // 4 sản phẩm liên quan
            ViewBag.RelatedProducts = db.SanPham
                .Where(x => x.MaNhom == sp.MaNhom && x.MaSP != sp.MaSP)
                .OrderByDescending(x => x.MaSP)
                .Take(4)
                .ToList();

            return View(sp);
        }
    }
}
