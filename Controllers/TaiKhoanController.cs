using Microsoft.AspNetCore.Mvc;
using VVD_2210900012_DATN.Models;
using System.Linq;

namespace VVD_2210900012_DATN.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly BookstoreContext _context;

        public TaiKhoanController(BookstoreContext context)
        {
            _context = context;
        }

        // LOGIN   
        public IActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangNhap(string TenDangNhap, string MatKhau)
        {
            var user = _context.NguoiDungs
                .FirstOrDefault(x => x.TenDangNhap == TenDangNhap && x.MatKhau == MatKhau);

            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.MaNguoiDung);
            HttpContext.Session.SetString("TenNguoiDung", user.TenDangNhap);
            HttpContext.Session.SetString("VaiTro", user.VaiTro ?? "khachhang");

            if (user.VaiTro == "admin")
            {
                return RedirectToAction("Index", "Home", new { area = "Admins" });
            }

            return RedirectToAction("Index", "Home");
        }

        //  ĐĂNG KÝ (THÊM MỚI)   
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangKy(string TenDangNhap, string MatKhau, string XacNhanMatKhau)
        {
            if (MatKhau != XacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu không khớp";
                return View();
            }

            var check = _context.NguoiDungs
                .FirstOrDefault(x => x.TenDangNhap == TenDangNhap);

            if (check != null)
            {
                ViewBag.Error = "Tài khoản đã tồn tại";
                return View();
            }

            var user = new NguoiDung
            {
                TenDangNhap = TenDangNhap,
                MatKhau = MatKhau,
                VaiTro = "khachhang"
            };

            _context.NguoiDungs.Add(user);
            _context.SaveChanges();

            return RedirectToAction("DangNhap");
        }

        // LOGOUT   
        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("DangNhap");
        }
    }

}
