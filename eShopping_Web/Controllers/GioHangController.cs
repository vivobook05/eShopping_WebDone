using eShopping_Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace eShopping_Web.Controllers
{
    public class GioHangController : Controller
    {
        private e_Shopping_DBEntities1 db = new e_Shopping_DBEntities1();

        // 1. Lấy giỏ hàng
        private List<CartItem> LayGioHang()
        {
            var cart = Session["GIOHANG"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["GIOHANG"] = cart;
            }
            return cart;
        }

        // 2. Xem giỏ hàng
        public ActionResult Index()
        {
            return View(LayGioHang());
        }

        // ==============================
        // 3. AJAX thêm sản phẩm
        // ==============================
        [HttpPost]
        public JsonResult ThemVaoGio(int maSP)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp == null)
                return Json(new { status = false, message = "Sản phẩm không tồn tại!" });

            if (sp.SoLuongTon <= 0)
                return Json(new { status = false, message = "Sản phẩm này đã hết hàng!" });

            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonGia = sp.DonGia,
                    SoLuong = 1,
                    HinhAnh = sp.HinhAnh
                });
            }
            else
            {
                if (item.SoLuong + 1 > sp.SoLuongTon)
                    return Json(new { status = false, message = "Kho chỉ còn " + sp.SoLuongTon + " sản phẩm!" });

                item.SoLuong++;
            }

            Session["GIOHANG"] = cart;

            return Json(new
            {
                status = true,
                message = "Đã thêm vào giỏ!",
                totalQty = cart.Sum(x => x.SoLuong)
            });
        }

        // 4. Thêm cũ
        public ActionResult Them(int maSP)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp == null) return HttpNotFound();

            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonGia = sp.DonGia,
                    SoLuong = 1,
                    HinhAnh = sp.HinhAnh
                });
            }
            else
            {
                item.SoLuong++;
            }

            Session["GIOHANG"] = cart;
            return RedirectToAction("Index");
        }

        // 5. Xóa item
        public ActionResult Xoa(int maSP)
        {
            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);
            if (item != null)
            {
                cart.Remove(item);
                Session["GIOHANG"] = cart;
            }

            return RedirectToAction("Index");
        }

        // ==============================
        // 6. Cập nhật số lượng
        // ==============================
        [HttpPost]
        public JsonResult CapNhatSoLuongItem(int maSP, int soLuong)
        {
            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);
            if (item == null) return Json(new { status = false });

            var sp = db.SanPham.Find(maSP);
            if (sp == null) return Json(new { status = false });

            if (soLuong > sp.SoLuongTon)
            {
                return Json(new
                {
                    status = false,
                    message = "Kho chỉ còn " + sp.SoLuongTon,
                    maxStock = sp.SoLuongTon
                });
            }

            item.SoLuong = soLuong < 1 ? 1 : soLuong;
            Session["GIOHANG"] = cart;

            return Json(new
            {
                status = true,
                thanhTien = item.ThanhTien.ToString("N0") + " đ",
                tongTien = cart.Sum(x => x.ThanhTien).ToString("N0") + " đ"
            });
        }

        // ==============================
        // 7. Thanh toán ngay (QUAN TRỌNG)
        // ==============================
        public ActionResult ThanhToanNgay()
        {
            // KIỂM TRA SỬ DỤNG SESSION CHUẨN
            if (Session["User"] == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            return View(LayGioHang());
        }
    }

}
