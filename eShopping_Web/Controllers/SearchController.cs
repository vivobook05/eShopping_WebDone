using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class SearchController : Controller
    {
        private e_Shopping_DBEntities1 db = new e_Shopping_DBEntities1();

        public ActionResult KetQua(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return View(new List<SanPham>());

            var kq = db.SanPham
                .Where(sp => sp.TenSP.Contains(tuKhoa) ||
                             sp.HangSX.Contains(tuKhoa) ||
                             sp.MoTa.Contains(tuKhoa))
                .ToList();

            ViewBag.TuKhoa = tuKhoa;

            return View(kq);
        }
    }
}
