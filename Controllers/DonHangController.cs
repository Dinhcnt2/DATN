using Microsoft.AspNetCore.Mvc;
using VVD_2210900012_DATN.Models;
using System;
using System.Linq;
using System.Collections.Generic;

namespace VVD_2210900012_DATN.Controllers
{
    public class DonHangController : Controller
    {
        private readonly BookstoreContext _context;

        public DonHangController(BookstoreContext context)
        {
            _context = context;
        }

        // LẤY USER 
        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        //  VIEW THANH TOÁN 
        public IActionResult ThanhToan()
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            return View();
        }

        // XỬ LÝ THANH TOÁN 
        [HttpPost]
        public IActionResult ThanhToan(string hoTen, string soDienThoai, string diaChi)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("DangNhap", "TaiKhoan");

            //  lấy giỏ hàng
            var gioHang = _context.GioHangs
                .FirstOrDefault(x => x.MaNguoiDung == userId);

            if (gioHang == null)
                return RedirectToAction("Index", "GioHang");

            // lấy danh sách sản phẩm
            var list = _context.GioHangChiTiets
                .Where(x => x.GioHangId == gioHang.MaGioHang)
                .ToList();

            if (!list.Any())
                return RedirectToAction("Index", "GioHang");

            //  TÍNH LẠI TỔNG TIỀN 
            decimal tongTien = list.Sum(x => x.ThanhTien);

            //  TẠO ĐƠN HÀNG
            var donHang = new DonHang
            {
                MaDonHangCode = "DH" + DateTime.Now.Ticks,
                HoTen = hoTen,
                SoDienThoai = soDienThoai,
                DiaChi = diaChi,
                TongTien = tongTien,
                TrangThai = "ChoXacNhan",
                TrangThaiThanhToan = "ChuaThanhToan",
                NgayDat = DateTime.Now,
                MaNguoiDung = userId.Value
            };

            _context.DonHangs.Add(donHang);
            _context.SaveChanges();

            // CHI TIẾT ĐƠN HÀNG
            foreach (var item in list)
            {
                var chiTiet = new ChiTietDonHang
                {
                    MaDonHang = donHang.MaDonHang,
                    BienTheId = item.BienTheId,
                    SoLuong = item.SoLuong,
                    DonGia = item.DonGia,
                    ThanhTien = item.ThanhTien
                };

                _context.ChiTietDonHangs.Add(chiTiet);
            }

            _context.SaveChanges();

            //  XOÁ GIỎ HÀNG
            _context.GioHangChiTiets.RemoveRange(list);
            gioHang.TongTien = 0;
            _context.SaveChanges();

            return RedirectToAction("ThanhCong");
        }

        // TRANG THÀNH CÔNG 
        public IActionResult ThanhCong()
        {
            return View();
        }
    }
}
