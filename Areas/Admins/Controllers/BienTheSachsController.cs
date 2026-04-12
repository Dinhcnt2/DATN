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
    public class BienTheSachsController : Controller
    {
        private readonly BookstoreContext _context;

        public BienTheSachsController(BookstoreContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var data = _context.BienTheSaches
                .Include(x => x.SanPham)
                .Include(x => x.LoaiBia)
                .Include(x => x.NgonN);

            return View(await data.ToListAsync());
        }

        // ================= DETAILS =================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var data = await _context.BienTheSaches
                .Include(x => x.SanPham)
                .Include(x => x.LoaiBia)
                .Include(x => x.NgonN)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();

            return View(data);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            ViewData["LoaiBiaId"] = new SelectList(_context.LoaiBia, "MaLoaiBia", "TenLoaiBia");
            ViewData["NgonNguId"] = new SelectList(_context.NgonNgus, "MaNgonNgu", "TenNgonNgu");
            ViewData["SanPhamId"] = new SelectList(_context.SanPhams, "Id", "TenSach");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BienTheSach model)
        {
            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "✅ Thêm biến thể thành công";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var data = await _context.BienTheSaches.FindAsync(id);
            if (data == null) return NotFound();

            ViewData["LoaiBiaId"] = new SelectList(_context.LoaiBia, "MaLoaiBia", "TenLoaiBia", data.LoaiBiaId);
            ViewData["NgonNguId"] = new SelectList(_context.NgonNgus, "MaNgonNgu", "TenNgonNgu", data.NgonNguId);
            ViewData["SanPhamId"] = new SelectList(_context.SanPhams, "Id", "TenSach", data.SanPhamId);

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BienTheSach model)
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

            var data = await _context.BienTheSaches
                .Include(x => x.SanPham)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null) return NotFound();

            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bienThe = await _context.BienTheSaches.FindAsync(id);

            if (bienThe == null)
                return NotFound();

            // 🔥 FIX LỖI FOREIGN KEY
            var dangDuocDung = _context.ChiTietDonHangs
                .Any(x => x.BienTheId == id);

            if (dangDuocDung)
            {
                TempData["Error"] = "❌ Không thể xoá! Biến thể đã có trong đơn hàng";
                return RedirectToAction(nameof(Index));
            }

            _context.BienTheSaches.Remove(bienThe);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Xoá thành công";
            return RedirectToAction(nameof(Index));
        }

        private bool BienTheSachExists(int id)
        {
            return _context.BienTheSaches.Any(e => e.Id == id);
        }
    }
}
