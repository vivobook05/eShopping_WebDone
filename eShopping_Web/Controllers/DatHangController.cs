using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;
using System.Data.Entity;

// 💌 THÊM DÒNG NÀY ĐỂ GỌI EMAIL SERVICE
using eShopping_Web.Services;

namespace eShopping_Web.Controllers
{
    public class DatHangController : Controller
    {
        private e_Shopping_DBEntities1 db = new e_Shopping_DBEntities1();

        // ===========================
        // MÀN HÌNH THANH TOÁN
        // ===========================
        public ActionResult ThanhToan()
        {
            if (Session["MaKH"] == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var gio = Session["GIOHANG"] as List<CartItem>;

            if (gio == null || !gio.Any())
            {
                ViewBag.GioHang = new List<CartItem>();
                ViewBag.TienHang = 0;
            }
            else
            {
                ViewBag.GioHang = gio;
                ViewBag.TienHang = gio.Sum(x => x.ThanhTien);
            }

            ViewBag.KhuVuc = db.KhuVucGiaoHang.ToList();
            ViewBag.PhiThuong = 0;

            return View();
        }

        // ===========================
        // XỬ LÝ ĐẶT HÀNG
        // ===========================
        [HttpPost]
        public ActionResult ThanhToan(int maKV, int hinhThucGiao,
string nguoiNhan, string diaChiNhan, string sdtNhan,
string loaiThe, string soThe, string ngayHetHan,
string chuThe, string csv)
        {
            if (Session["MaKH"] == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var cart = Session["GIOHANG"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                TempData["Loi"] = "Giỏ hàng trống!";
                return RedirectToAction("Index", "GioHang");
            }

            var kv = db.KhuVucGiaoHang.Find(maKV);
            if (kv == null)
            {
                ModelState.AddModelError("", "Khu vực giao hàng không hợp lệ.");
                ViewBag.KhuVuc = db.KhuVucGiaoHang.ToList();
                return View();
            }

            decimal tienHang = cart.Sum(x => x.ThanhTien);

            decimal phi = 0;
            if (hinhThucGiao == 1) phi = kv.PhiThuong;
            if (hinhThucGiao == 2) phi = tienHang >= 1000000 ? 0 : kv.PhiNhanh;
            if (hinhThucGiao == 3) phi = tienHang >= 5000000 ? 0 : kv.PhiTrongNgay;

            decimal tongTien = tienHang + phi;

            if (!KiemTraThe(soThe, csv, ngayHetHan, loaiThe))
            {
                ModelState.AddModelError("", "Thông tin thẻ không hợp lệ!");
                ViewBag.KhuVuc = db.KhuVucGiaoHang.ToList();
                return View();
            }

            // Tạo đơn hàng
            var dh = new DonHang
            {
                MaKH = (int)Session["MaKH"],
                NgayDat = DateTime.Now,
                MaKV = maKV,
                HinhThucGiao = hinhThucGiao,
                NguoiNhan = nguoiNhan,
                DiaChiNhan = diaChiNhan,
                SDTNhan = sdtNhan,
                TienHang = tienHang,
                PhiGiaoHang = phi,
                TongTien = tongTien,
                MaTrangThai = 0
            };

            db.DonHang.Add(dh);
            db.SaveChanges();  // LƯU ĐỂ CÓ MÃ ĐƠN

            foreach (var item in cart)
            {
                db.ChiTietDonHang.Add(new ChiTietDonHang
                {
                    MaDH = dh.MaDH,
                    MaSP = item.MaSP,
                    SoLuong = item.SoLuong,
                    DonGia = item.DonGia
                });

                var sp = db.SanPham.Find(item.MaSP);
                if (sp != null)
                {
                    sp.SoLuongTon -= item.SoLuong;
                    sp.ConHang = sp.SoLuongTon > 0;
                }
            }

            db.SaveChanges();
            Session.Remove("GIOHANG");

            // ================================
            // 📩 GỬI EMAIL XÁC NHẬN ĐƠN HÀNG
            // ================================
            var kh = db.KhachHang.Find(dh.MaKH);

            string body = EmailTemplates.OrderSuccess(
                kh.HoTen,
                dh.MaDH,
                dh.TongTien
            );

            bool sent = EmailService.SendMail(
                kh.Email,
                $"Xác nhận đơn hàng #{dh.MaDH}",
                body
            );

            TempData["MailStatus"] = sent
                ? "✔ Email xác nhận đã được gửi thành công!"
                : "⚠ Đơn hàng tạo thành công nhưng KHÔNG gửi được email xác nhận!";

            // ================================

            return Redirect("/DatHang/ThanhCong?id=" + dh.MaDH);
        }


        // ===========================
        // HÀM HỖ TRỢ
        // ===========================
        private bool KiemTraThe(string soThe, string csv, string ngayHetHan, string loaiThe)
        {
            soThe = soThe.Replace(" ", "");

            if (loaiThe == "American")
            {
                if (soThe.Length != 15) return false;
                if (csv.Length != 4) return false;
            }
            else
            {
                if (soThe.Length != 16) return false;
                if (csv.Length != 3) return false;
            }

            DateTime ex;

            if (!DateTime.TryParseExact(
                    ngayHetHan,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out ex))
            {
                return false;
            }

            if (ex < DateTime.Today) return false;

            return true;
        }

        private string MaskCard(string soThe)
        {
            if (soThe.Length < 4) return "****";
            return new string('*', soThe.Length - 4) + soThe.Substring(soThe.Length - 4);
        }

        // ===========================
        //  ĐƠN HÀNG CỦA TÔI
        // ===========================
        public ActionResult DonHangCuaToi()
        {
            if (Session["MaKH"] == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            int maKH = (int)Session["MaKH"];

            var ds = db.DonHang
                       .Where(d => d.MaKH == maKH)
                       .OrderByDescending(d => d.NgayDat)
                       .ToList();

            return View(ds);
        }

        // ===========================
        //  CHI TIẾT ĐƠN HÀNG
        // ===========================
        public ActionResult ChiTiet(int id)
        {
            if (Session["MaKH"] == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            int maKH = (int)Session["MaKH"];

            var dh = db.DonHang
                       .Include(d => d.ChiTietDonHang.Select(ct => ct.SanPham))
                       .FirstOrDefault(d => d.MaDH == id && d.MaKH == maKH);

            if (dh == null) return HttpNotFound();

            return View(dh);
        }

        public ActionResult ThanhCong(int id)
        {
            var dh = db.DonHang.Find(id);
            if (dh == null) return HttpNotFound();

            return View(dh);
        }
    }
}
