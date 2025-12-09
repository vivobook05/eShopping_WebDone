using System;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class TaiKhoanController : Controller
    {
        private e_Shopping_DBEntities1 db = new e_Shopping_DBEntities1();

        // ====== Hàm mã hóa mật khẩu ======
        private string Hash(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return string.Concat(bytes.Select(b => b.ToString("x2")));
            }
        }

        // ===============================
        //        ĐĂNG KÝ
        // ===============================
        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(DangKyVM model, string NhapLaiMatKhau)
        {
            if (!ModelState.IsValid)
                return View(model);

            // ============================
            // 1) Kiểm tra mật khẩu nhập lại
            // ============================
            if (model.MatKhau != NhapLaiMatKhau)
            {
                ModelState.AddModelError("", "Mật khẩu xác nhận không khớp!");
                return View(model);
            }

            // ============================
            // 2) Kiểm tra Username ký tự đặc biệt
            // ============================
            if (!System.Text.RegularExpressions.Regex.IsMatch(model.TenDangNhap, "^[a-zA-Z0-9_]+$"))
            {
                ModelState.AddModelError("", "Tên đăng nhập chỉ được chứa chữ, số và dấu gạch dưới (_).");
                return View(model);
            }

            // ============================
            // 3) Kiểm tra trùng Username
            // ============================
            if (db.TaiKhoan.Any(t => t.TenDangNhap == model.TenDangNhap.Trim()))
            {
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại!");
                return View(model);
            }

            // ============================
            // 4) Kiểm tra định dạng SĐT 10–11 số
            // ============================
            if (!System.Text.RegularExpressions.Regex.IsMatch(model.DienThoai, @"^0\d{9,10}$"))
            {
                ModelState.AddModelError("", "Số điện thoại phải có 10 hoặc 11 số và bắt đầu bằng 0.");
                return View(model);
            }

            // ============================
            // 5) Kiểm tra trùng SĐT
            // ============================
            if (db.KhachHang.Any(k => k.DienThoai == model.DienThoai.Trim()))
            {
                ModelState.AddModelError("", "Số điện thoại đã được sử dụng!");
                return View(model);
            }

            // ============================
            // 6) Kiểm tra trùng Email
            // ============================
            if (db.KhachHang.Any(k => k.Email == model.Email.Trim()))
            {
                ModelState.AddModelError("", "Email đã được sử dụng!");
                return View(model);
            }

            // ============================
            // Tiếp tục xử lý đăng ký
            // ============================
            try
            {
                var tk = new TaiKhoan
                {
                    TenDangNhap = model.TenDangNhap.Trim(),
                    MatKhauHash = Hash(model.MatKhau),
                    LoaiTaiKhoan = "Khach",
                    TrangThai = true,
                    NgayTao = DateTime.Now
                };

                db.TaiKhoan.Add(tk);
                db.SaveChanges();

                KhachHang kh = new KhachHang
                {
                    HoTen = model.HoTen,
                    NgaySinh = model.NgaySinh,
                    CMND = model.CMND,
                    DiaChi = model.DiaChi,
                    DienThoai = model.DienThoai.Trim(),
                    Email = model.Email.Trim(),
                    MaTK = tk.MaTK
                };

                db.KhachHang.Add(kh);
                db.SaveChanges();

                // lưu session
                Session["User"] = kh;
                Session["MaKH"] = kh.MaKH;
                Session["TenKH"] = kh.HoTen;
                Session["UserPhone"] = kh.DienThoai;
                Session["UserEmail"] = kh.Email;
                Session["UserAddress"] = kh.DiaChi;

                // ====== THÔNG BÁO ĐĂNG KÝ THÀNH CÔNG ======
                TempData["SuccessRegister"] = "🎉 Đăng ký thành công! Chào mừng " + kh.HoTen + "!";

                return RedirectToAction("Index", "TrangChu");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi hệ thống: " + (ex.InnerException?.Message ?? ex.Message));
                return View(model);
            }
        }

        // ===============================
        //        ĐĂNG NHẬP
        // ===============================
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(string TenDangNhap, string MatKhau)
        {
            string passHash = Hash(MatKhau);

            // 1. Kiểm tra tài khoản trong bảng TaiKhoan
            var tk = db.TaiKhoan
                       .FirstOrDefault(t => t.TenDangNhap == TenDangNhap.Trim()
                                         && t.MatKhauHash == passHash);

            if (tk == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng!");
                return View();
            }

            // 2. Kiểm tra loại tài khoản (Admin / Khách)
            if (tk.LoaiTaiKhoan == "Khach")
            {
                // Lấy thông tin Khách Hàng theo MaTK
                var kh = db.KhachHang.FirstOrDefault(k => k.MaTK == tk.MaTK);

                if (kh == null)
                {
                    ModelState.AddModelError("", "Không tìm thấy thông tin khách hàng!");
                    return View();
                }

                // Lưu session cho khách hàng
                Session["User"] = kh;
                Session["MaKH"] = kh.MaKH;
                Session["TenKH"] = kh.HoTen;


                // ⭐ THÊM 3 DÒNG NÀY ⭐
                Session["UserPhone"] = kh.DienThoai;
                Session["UserEmail"] = kh.Email;
                Session["UserAddress"] = kh.DiaChi;

                return RedirectToAction("Index", "TrangChu");
            }

            if (tk.LoaiTaiKhoan == "Admin")
            {
                var ad = db.Admin.FirstOrDefault(a => a.MaTK == tk.MaTK);

                Session["Admin"] = ad;
                Session["AdminName"] = ad.HoTen;

                return RedirectToAction("Index", "Admin");
            }

            ModelState.AddModelError("", "Loại tài khoản không hợp lệ!");
            return View();
        }

        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("DangNhap");
        }
        public ActionResult ThongTinCaNhan()
        {
            if (Session["MaKH"] == null)
                return RedirectToAction("DangNhap");

            int id = Convert.ToInt32(Session["MaKH"]);
            var khach = db.KhachHang.Find(id);

            return View(khach);
        }

        [HttpPost]
        public ActionResult ThongTinCaNhan(KhachHang model)
        {
            if (Session["MaKH"] == null)
                return RedirectToAction("DangNhap");

            var kh = db.KhachHang.Find(model.MaKH);

            if (kh == null)
                return HttpNotFound();

            kh.HoTen = model.HoTen;
            kh.NgaySinh = model.NgaySinh;
            kh.CMND = model.CMND;
            kh.DiaChi = model.DiaChi;
            kh.DienThoai = model.DienThoai;
            kh.Email = model.Email;

            db.SaveChanges();

            TempData["ThongBao"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("ThongTinCaNhan");
        }

    }
}
