using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VVD_2210900012_DATN.Models;
using System.Linq;
using System.Collections.Generic;

namespace VVD_2210900012_DATN.Controllers
{
    public class SachController : Controller
    {
        private readonly BookstoreContext _context;

        public SachController(BookstoreContext context)
        {
            _context = context;
        }

        // ===== TRANG SÁCH (BÁN CHẠY) =====
        public IActionResult Index()
        {
            var sachBanChay = (from ct in _context.ChiTietDonHangs
                               join bt in _context.BienTheSaches on ct.BienTheId equals bt.Id
                               join sp in _context.SanPhams on bt.SanPhamId equals sp.Id
                               group ct by new { sp.Id, sp.TenSach, sp.AnhBia, sp.GiaGoc } into g
                               select new
                               {
                                   Id = g.Key.Id,
                                   TenSach = g.Key.TenSach,
                                   AnhBia = g.Key.AnhBia,
                                   Gia = g.Key.GiaGoc,
                                   SoLuongBan = g.Sum(x => x.SoLuong)
                               })
                               .OrderByDescending(x => x.SoLuongBan)
                               .Take(12)
                               .ToList();

            return View(sachBanChay);
        }

        // ===== CHI TIẾT =====
        public IActionResult ChiTiet(int id)
        {
            var sach = _context.SanPhams
                .FirstOrDefault(x => x.Id == id);

            if (sach == null)
                return NotFound();

            return View(sach);
        }

        // ===== TÌM KIẾM =====
        public IActionResult TimKiem(string keyword)
        {
            List<SanPham> result;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                result = _context.SanPhams.ToList();
            }
            else
            {
                keyword = keyword.ToLower();

                result = _context.SanPhams
                    .Where(x => x.TenSach.ToLower().Contains(keyword))
                    .ToList();
            }

            ViewBag.Keyword = keyword;
            return View(result);
        }

        // ===== SEARCH AJAX =====
        [HttpGet]
        public IActionResult TimKiemAjax(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Json(new List<object>());

            keyword = keyword.ToLower();

            var data = _context.SanPhams
                .Where(x => x.TenSach.ToLower().Contains(keyword))
                .Select(x => new
                {
                    id = x.Id,
                    ten = x.TenSach,
                    gia = x.GiaSauGiam ?? x.GiaGoc,
                    anh = x.AnhBia
                })
                .Take(10)
                .ToList();
            return Json(data);
        }
    }
}
