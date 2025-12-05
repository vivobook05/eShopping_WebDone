using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        public ActionResult Index()
        {
            ViewBag.Menu = "Dashboard";

            ViewBag.TongSanPham = db.SanPham.Count();
            ViewBag.TongNhom = db.NhomSanPham.Count();
            ViewBag.TongDonHang = db.DonHang.Count();
            ViewBag.TongDoanhThu = db.DonHang.Sum(d => (decimal?)d.TongTien) ?? 0;

            var donHangMoi = db.DonHang
                               .OrderByDescending(d => d.NgayDat)
                               .Take(5)
                               .ToList();

            return View(donHangMoi);
        }
    }
}
