using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class AdminController : Controller
    {
        private e_Shopping_DBEntities1 db = new e_Shopping_DBEntities1();

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["Admin"] != null)
                return RedirectToAction("Index", "Admin");

            return View();
        }

        [HttpPost]
        public ActionResult Login(string TenDangNhap, string MatKhau)
        {
            if (TenDangNhap == "admin" && MatKhau == "123")
            {
                Session["Admin"] = true;
                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }
        // ================= DASHBOARD =================
        public ActionResult Index()
        {
            if (Session["Admin"] == null)
                return RedirectToAction("Login");

            AdminDashboardVM vm = new AdminDashboardVM();

            // ----- Tổng quan -----
            vm.TongSanPham = db.SanPham.Count();
            vm.TongDonHang = db.DonHang.Count();
            vm.TongKhachHang = db.KhachHang.Count();
            vm.TongDoanhThu = db.DonHang.Sum(d => (decimal?)d.TongTien) ?? 0;

            // ----- Trạng thái đơn hàng -----
            vm.DonMoi = db.DonHang.Count(d => d.MaTrangThai == 0);
            vm.DonDaXacNhan = db.DonHang.Count(d => d.MaTrangThai == 1);
            vm.DonDangGiao = db.DonHang.Count(d => d.MaTrangThai == 2);
            vm.DonHoanThanh = db.DonHang.Count(d => d.MaTrangThai == 3);
            vm.DonDaHuy = db.DonHang.Count(d => d.MaTrangThai == 4);

            // ----- Top 5 sản phẩm -----
            vm.TopSanPham = db.ChiTietDonHang
                .GroupBy(ct => new { ct.MaSP, ct.SanPham.TenSP })
                .Select(g => new TopSanPhamVM
                {
                    MaSP = g.Key.MaSP,
                    TenSP = g.Key.TenSP,
                    SoLuong = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                })
                .OrderByDescending(x => x.SoLuong)
                .Take(5)
                .ToList();

            // ----- Sản phẩm sắp hết hàng -----
            vm.SapHetHang = db.SanPham.Where(s => s.SoLuongTon <= 5).ToList();


            // ===== DOANH THU 6 THÁNG GẦN NHẤT =====
            vm.ThongKeThang = new List<ThongKeThangVM>();
            vm.SixMonthLabels = new List<string>();
            vm.SixMonthRevenue = new List<decimal>();

            DateTime start = DateTime.Now.AddMonths(-5);

            for (int i = 0; i < 6; i++)
            {
                var month = start.AddMonths(i);

                vm.SixMonthLabels.Add(month.ToString("MM/yyyy"));

                decimal revenue = db.DonHang
                    .Where(d => d.NgayDat.Month == month.Month && d.NgayDat.Year == month.Year)
                    .Sum(d => (decimal?)d.TongTien) ?? 0;

                int orderCount = db.DonHang
                    .Count(d => d.NgayDat.Month == month.Month && d.NgayDat.Year == month.Year);

                vm.SixMonthRevenue.Add(revenue);

                vm.ThongKeThang.Add(new ThongKeThangVM
                {
                    ThangLabel = month.ToString("MM/yyyy"),
                    Revenue = revenue,
                    OrderCount = orderCount
                });
            }

            // ===== THỐNG KÊ 7 NGÀY GẦN NHẤT =====
            vm.NgayLabels = new List<string>();
            vm.NgayDoanhThu = new List<decimal>();
            vm.NgaySoDon = new List<int>();

            for (int i = 6; i >= 0; i--)
            {
                var day = DateTime.Now.AddDays(-i).Date;

                vm.NgayLabels.Add(day.ToString("dd/MM"));

                var startDay = day;
                var endDay = day.AddDays(1);

                decimal doanhThu = db.DonHang
                    .Where(d => d.NgayDat >= startDay && d.NgayDat < endDay)
                    .Sum(d => (decimal?)d.TongTien) ?? 0;

                int soDon = db.DonHang
                    .Count(d => d.NgayDat >= startDay && d.NgayDat < endDay);

                vm.NgayDoanhThu.Add(doanhThu);
                vm.NgaySoDon.Add(soDon);
            }

            return View(vm);
        }

        public ActionResult Logout()
        {
            Session.Remove("Admin");
            return RedirectToAction("Login", "Admin");
        }

        public ActionResult SanPham()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Quản lý sản phẩm";

            var ds = db.SanPham.OrderByDescending(x => x.MaSP).ToList();
            return View(ds);
        }

        public ActionResult ThemSanPham()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Thêm sản phẩm";
            ViewBag.MaNhom = new SelectList(db.NhomSanPham, "MaNhom", "TenNhom");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemSanPham(SanPham sp,
                                HttpPostedFileBase ImageFile,
                                IEnumerable<HttpPostedFileBase> ImageList)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            if (ModelState.IsValid)
            {
                // ===============================
                // 1) LƯU ẢNH CHÍNH
                // ===============================
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(ImageFile.FileName);
                    string folderPath = Server.MapPath("~/Images/");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string path = Path.Combine(folderPath, fileName);
                    ImageFile.SaveAs(path);

                    sp.HinhAnh = "/Images/" + fileName;
                }
                else
                {
                    sp.HinhAnh = "";
                }

                // ===============================
                // 2) TẠO MÃ SẢN PHẨM
                // ===============================
                sp.MaCode = "SP" + DateTime.Now.ToString("ddMMyyHHmm");

                // Gán nhóm mặc định nếu null
                if (sp.MaNhom == null)
                {
                    var nhom = db.NhomSanPham.FirstOrDefault();
                    sp.MaNhom = nhom != null ? nhom.MaNhom : 1;
                }

                if (string.IsNullOrEmpty(sp.HangSX))
                    sp.HangSX = "Đang cập nhật";

                // Lưu vào DB để lấy MaSP
                db.SanPham.Add(sp);
                db.SaveChanges();

                // ===============================
                // 3) LƯU ẢNH PHỤ
                // ===============================
                if (ImageList != null)
                {
                    foreach (var img in ImageList)
                    {
                        if (img != null && img.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(img.FileName);
                            string folderPath = Server.MapPath("~/Images/");
                            if (!Directory.Exists(folderPath))
                                Directory.CreateDirectory(folderPath);

                            string path = Path.Combine(folderPath, fileName);
                            img.SaveAs(path);

                            db.SanPhamHinhAnh.Add(new SanPhamHinhAnh
                            {
                                MaSP = sp.MaSP,
                                HinhAnh = "/Images/" + fileName
                            });
                        }
                    }

                    db.SaveChanges();
                }

                return RedirectToAction("SanPham");
            }

            ViewBag.MaNhom = new SelectList(db.NhomSanPham, "MaNhom", "TenNhom", sp.MaNhom);
            return View(sp);
        }

        public ActionResult SuaSanPham(int id)
        {
            var sp = db.SanPham.Find(id);
            if (sp == null)
                return HttpNotFound();

            ViewBag.AnhPhu = db.SanPhamHinhAnh.Where(x => x.MaSP == id).ToList();

            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaSanPham(SanPham sp,
                               HttpPostedFileBase ImageUpload,
                               IEnumerable<HttpPostedFileBase> ImageList)
        {
            var sanPhamDB = db.SanPham.Find(sp.MaSP);

            if (sanPhamDB == null)
                return HttpNotFound();

            // ====== CẬP NHẬT THÔNG TIN ======
            sanPhamDB.TenSP = sp.TenSP;
            sanPhamDB.DonGia = sp.DonGia;
            sanPhamDB.SoLuongTon = sp.SoLuongTon;
            sanPhamDB.HangSX = sp.HangSX;
            sanPhamDB.MoTa = sp.MoTa;
            sanPhamDB.ThongSo = sp.ThongSo;

            // ====== CẬP NHẬT ẢNH CHÍNH ======
            if (ImageUpload != null && ImageUpload.ContentLength > 0)
            {
                string fileName = Path.GetFileName(ImageUpload.FileName);
                string folder = Server.MapPath("~/Content/images/");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string path = Path.Combine(folder, fileName);
                ImageUpload.SaveAs(path);

                sanPhamDB.HinhAnh = "/Content/images/" + fileName;
            }

            // ====== THÊM ẢNH PHỤ MỚI ======
            if (ImageList != null)
            {
                foreach (var img in ImageList)
                {
                    if (img != null && img.ContentLength > 0)
                    {
                        string filename = Path.GetFileName(img.FileName);
                        string folder = Server.MapPath("~/Content/images/");
                        string path = Path.Combine(folder, filename);

                        img.SaveAs(path);

                        db.SanPhamHinhAnh.Add(new SanPhamHinhAnh
                        {
                            MaSP = sp.MaSP,
                            HinhAnh = "/Content/images/" + filename
                        });
                    }
                }
            }

            db.SaveChanges();
            return RedirectToAction("SuaSanPham", new { id = sp.MaSP });
        }

        public ActionResult XoaAnhPhu(int id)
        {
            var img = db.SanPhamHinhAnh.SingleOrDefault(x => x.MaHinh == id);
            if (img != null)
            {
                int maSP = img.MaSP;
                db.SanPhamHinhAnh.Remove(img);
                db.SaveChanges();

                return RedirectToAction("SuaSanPham", new { id = maSP });
            }

            return RedirectToAction("SanPham");
        }

        public ActionResult DonHang()
        {
            var ds = db.DonHang
            .Include("KhachHang")
            .OrderByDescending(d => d.NgayDat) // nếu NgayDat đúng tên
            .ToList();
           
            return View(ds);
        }

        public ActionResult ChiTietDonHang(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "DonHang";
            ViewBag.PageTitle = "Chi tiết đơn hàng";

            var don = db.DonHang.Find(id);
            if (don == null) return HttpNotFound();

            var chiTiet = db.ChiTietDonHang
                .Where(c => c.MaDH == id)
                .ToList();

            ViewBag.ChiTiet = chiTiet;
            return View(don);
        }

        [HttpPost]
        public ActionResult CapNhatTrangThai(int id, int trangThai)
        {
            var don = db.DonHang.Find(id);
            if (don == null) return HttpNotFound();

            don.MaTrangThai = trangThai;
            db.SaveChanges();

            return RedirectToAction("DonHang");
        }

        public ActionResult KhachHang()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "KhachHang";
            ViewBag.PageTitle = "Quản lý khách hàng";

            var ds = db.KhachHang
                       .OrderByDescending(k => k.MaKH)
                       .ToList();

            return View(ds);
        }

        public ActionResult ChiTietKhachHang(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "KhachHang";
            ViewBag.PageTitle = "Chi tiết khách hàng";

            var kh = db.KhachHang.Find(id);
            if (kh == null) return HttpNotFound();

            var don = db.DonHang.Where(d => d.MaKH == id).ToList();
            ViewBag.DonHang = don;
            ViewBag.TongChiTieu = don.Sum(d => (decimal?)d.TongTien) ?? 0;

            return View(kh);
        }
        // GET
        public ActionResult XoaSanPham(int id)
        {
            var sp = db.SanPham.Find(id);
            if (sp == null) return HttpNotFound();
            return View(sp);
        }

        // POST
        [HttpPost, ActionName("XoaSanPham")]
        [ValidateAntiForgeryToken]
        public ActionResult XoaSanPhamConfirmed(int id)
        {
            var sp = db.SanPham.Find(id);
            if (sp == null) return HttpNotFound();

            db.SanPham.Remove(sp);
            db.SaveChanges();

            return RedirectToAction("SanPham");  // ✔ đúng action tồn tại
        }

    }
}
