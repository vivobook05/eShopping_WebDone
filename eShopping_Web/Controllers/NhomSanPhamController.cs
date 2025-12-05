using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class NhomSanPhamController : Controller
    {
        private e_Shopping_DBEntities1 db = new e_Shopping_DBEntities1();

        // GET: /NhomSanPham/DanhSach
        public ActionResult DanhSach()
        {
            var data = db.NhomSanPham.ToList();
            return PartialView(data); // dùng partial cho menu
        }

        // /NhomSanPham/DanhSachTheoNhom/1
        public ActionResult DanhSachTheoNhom(int id)
        {
            var nhom = db.NhomSanPham.Find(id);
            if (nhom == null) return HttpNotFound();

            var dsSanPham = db.SanPham
                              .Where(sp => sp.MaNhom == id)
                              .ToList();

            ViewBag.MaNhom = id;
            ViewBag.TenNhom = nhom.TenNhom;

            return View(dsSanPham); // Views/NhomSanPham/DanhSachTheoNhom.cshtml
        }
    }
}
