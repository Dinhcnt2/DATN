using Microsoft.AspNetCore.Mvc;
using VVD_2210900012_DATN.Models;
using System.Linq;
using System.Collections.Generic;

namespace VVD_2210900012_DATN.Controllers
{
    public class GioHangController : Controller
    {
        private readonly BookstoreContext _context;

        public GioHangController(BookstoreContext context)
        {
            _context = context;
        }

        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        //  GIỎ HÀNG 
        public IActionResult Index()
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var gioHang = _context.GioHangs
                .FirstOrDefault(x => x.MaNguoiDung == userId);

            if (gioHang == null)
                return View(new List<GioHangChiTiet>());

            var list = _context.GioHangChiTiets
                .Where(x => x.GioHangId == gioHang.MaGioHang)
                .ToList();

            ViewBag.TongTien = gioHang.TongTien ?? 0;

            return View(list);
        }

        // MUA NGAY 
        public IActionResult MuaNgay(int id, int soLuong = 1)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            var sach = _context.SanPhams.FirstOrDefault(x => x.Id == id);
            if (sach == null)
                return NotFound();

            var bienThe = _context.BienTheSaches
                .FirstOrDefault(x => x.SanPhamId == id);

            if (bienThe == null)
            {
                //SỬA ĐÚNG TÊN 
                var loaiBia = _context.LoaiBia.FirstOrDefault();
                var ngonNgu = _context.NgonNgus.FirstOrDefault();

                if (loaiBia == null || ngonNgu == null)
                {
                    return Content(" Thiếu Loại Bìa hoặc Ngôn Ngữ");
                }

                bienThe = new BienTheSach
                {
                    SanPhamId = id,
                    LoaiBiaId = loaiBia.MaLoaiBia,
                    NgonNguId = ngonNgu.MaNgonNgu,
                    SoLuongTon = 100
                };

                _context.BienTheSaches.Add(bienThe);
                _context.SaveChanges();
            }

            var gioHang = _context.GioHangs
                .FirstOrDefault(x => x.MaNguoiDung == userId);

            if (gioHang == null)
            {
                gioHang = new GioHang
                {
                    MaNguoiDung = userId.Value,
                    TongTien = 0
                };

                _context.GioHangs.Add(gioHang);
                _context.SaveChanges();
            }

            decimal gia = sach.GiaSauGiam ?? sach.GiaGoc;

            var item = _context.GioHangChiTiets
                .FirstOrDefault(x =>
x.GioHangId == gioHang.MaGioHang &&
                    x.BienTheId == bienThe.Id);

            if (item != null)
            {
                item.SoLuong += soLuong;
                item.ThanhTien = item.SoLuong * item.DonGia;
            }
            else
            {
                _context.GioHangChiTiets.Add(new GioHangChiTiet
                {
                    GioHangId = gioHang.MaGioHang,
                    BienTheId = bienThe.Id,
                    SoLuong = soLuong,
                    DonGia = gia,
                    ThanhTien = gia * soLuong
                });
            }

            gioHang.TongTien = _context.GioHangChiTiets
                .Where(x => x.GioHangId == gioHang.MaGioHang)
                .Sum(x => x.ThanhTien);

            _context.SaveChanges();

            return RedirectToAction("Index", "GioHang");
        }
    }
}
