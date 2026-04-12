using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VVD_2210900012_DATN.Models;

namespace VVD_2210900012_DATN.Areas.Admins.Controllers
{
    [Area("Admins")]
    public class SanPhamsController : Controller
    {
        private readonly BookstoreContext _context;

        public SanPhamsController(BookstoreContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var data = _context.SanPhams.Include(x => x.DanhMuc);
            return View(await data.ToListAsync());
        }

        // ================= DETAILS =================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var data = await _context.SanPhams
                .Include(x => x.DanhMuc)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();

            return View(data);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "Id", "TenDanhMuc");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPham model)
        {
            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "✅ Thêm sách thành công";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var data = await _context.SanPhams.FindAsync(id);
            if (data == null) return NotFound();

            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "Id", "TenDanhMuc", data.DanhMucId);
            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPham model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "✅ Cập nhật thành công";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var data = await _context.SanPhams
.Include(x => x.DanhMuc)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();

            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);

            if (sanPham == null)
                return NotFound();

            // 🔥 LẤY BIẾN THỂ
            var bienThes = _context.BienTheSaches
                .Where(x => x.SanPhamId == id)
                .ToList();

            bool dangDuocDung = false;

            // 🔥 FIX LỖI WITH (KHÔNG DÙNG Contains)
            foreach (var bt in bienThes)
            {
                if (_context.ChiTietDonHangs.Any(x => x.BienTheId == bt.Id))
                {
                    dangDuocDung = true;
                    break;
                }
            }

            if (dangDuocDung)
            {
                TempData["Error"] = "❌ Không thể xoá! Sản phẩm đã có trong đơn hàng";
                return RedirectToAction(nameof(Index));
            }

            // 👉 XOÁ BIẾN THỂ TRƯỚC
            _context.BienTheSaches.RemoveRange(bienThes);

            // 👉 XOÁ SẢN PHẨM
            _context.SanPhams.Remove(sanPham);

            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Xoá sản phẩm thành công";

            return RedirectToAction(nameof(Index));
        }
    }
}
