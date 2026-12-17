using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.Models;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Areas.Admin.Controllers;
public class LoaiLeHoiController(AppDbContext db) : AdminController
{
    public async Task<IActionResult> Index() => View(await db.LoaiLeHoi.AsNoTracking().Include(x => x.LeHoiList).OrderBy(x => x.TenLoai).ToListAsync());
    [HttpGet] public IActionResult Create() => View("Form", new LoaiLeHoiVM());
    [HttpGet] public async Task<IActionResult> Edit(int id)
    {
        var x = await db.LoaiLeHoi.FindAsync(id);
        return x is null ? NotFound() : View("Form", new LoaiLeHoiVM { MaLoai = id, TenLoai = x.TenLoai, MoTa = x.MoTa, TrangThai = x.TrangThai });
    }
    [HttpPost] public Task<IActionResult> Create(LoaiLeHoiVM vm) { vm.MaLoai = 0; return Save(vm); }
    [HttpPost] public async Task<IActionResult> Edit(int id, LoaiLeHoiVM vm)
    {
        if (id != vm.MaLoai) return BadRequest();
        return await Save(vm);
    }
    private async Task<IActionResult> Save(LoaiLeHoiVM vm)
    {
        vm.TenLoai = vm.TenLoai?.Trim() ?? "";
        if (await db.LoaiLeHoi.AnyAsync(x => x.TenLoai == vm.TenLoai && x.MaLoai != vm.MaLoai)) ModelState.AddModelError("TenLoai", "Tên loại đã tồn tại.");
        if (!ModelState.IsValid) return View("Form", vm);
        var x = vm.MaLoai == 0 ? new LoaiLeHoi() : await db.LoaiLeHoi.FindAsync(vm.MaLoai);
        if (x is null) return NotFound();
        x.TenLoai = vm.TenLoai; x.MoTa = vm.MoTa; x.TrangThai = vm.TrangThai;
        if (vm.MaLoai == 0) db.Add(x);
        await db.SaveChangesAsync(); TempData["Success"] = "Đã lưu loại lễ hội.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost] public async Task<IActionResult> Delete(int id)
    {
        var x = await db.LoaiLeHoi.FindAsync(id);
        if (x is null) return NotFound();
        if (await db.LeHoi.AnyAsync(l => l.MaLoai == id)) TempData["Error"] = "Loại này đang được sử dụng.";
        else { db.Remove(x); await db.SaveChangesAsync(); TempData["Success"] = "Đã xóa loại lễ hội."; }
        return RedirectToAction(nameof(Index));
    }
}
