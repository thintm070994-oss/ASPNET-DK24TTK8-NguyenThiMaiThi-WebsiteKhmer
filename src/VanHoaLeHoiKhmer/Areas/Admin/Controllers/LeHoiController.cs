using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.Models;
using VanHoaLeHoiKhmer.Services;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Areas.Admin.Controllers;
public class LeHoiController(AppDbContext db, ILeHoiService service, IFileService files) : AdminController
{
    public async Task<IActionResult> Index(string? tuKhoa, int? maLoai, int trang = 1) => View(await service.TimKiemAsync(tuKhoa, maLoai, trang, true));
    [HttpGet] public async Task<IActionResult> Create() => View("Form", new LeHoiFormVM { CacLoai = await db.LoaiLeHoi.AsNoTracking().ToListAsync() });
    [HttpGet] public async Task<IActionResult> Edit(int id)
    {
        var x = await db.LeHoi.FindAsync(id);
        return x is null ? NotFound() : View("Form", new LeHoiFormVM {
            MaLeHoi = id, TieuDe = x.TieuDe, MaLoai = x.MaLoai, MoTaNgan = x.MoTaNgan, NoiDung = x.NoiDung,
            ThoiGianToChuc = x.ThoiGianToChuc, DiaDiem = x.DiaDiem, YNghia = x.YNghia, AnhDaiDien = x.AnhDaiDien,
            NoiBat = x.NoiBat, TrangThai = x.TrangThai, CacLoai = await db.LoaiLeHoi.AsNoTracking().ToListAsync() });
    }
    [HttpPost] public Task<IActionResult> Create(LeHoiFormVM vm) { vm.MaLeHoi = 0; return Save(vm); }
    [HttpPost] public Task<IActionResult> Edit(int id, LeHoiFormVM vm) => id != vm.MaLeHoi ? Task.FromResult<IActionResult>(BadRequest()) : Save(vm);
    private async Task<IActionResult> Save(LeHoiFormVM vm)
    {
        vm.CacLoai = await db.LoaiLeHoi.AsNoTracking().ToListAsync();
        if (!vm.CacLoai.Any(x => x.MaLoai == vm.MaLoai)) ModelState.AddModelError("MaLoai", "Loại lễ hội không tồn tại.");
        var entity = vm.MaLeHoi == 0 ? new LeHoi() : await db.LeHoi.FindAsync(vm.MaLeHoi);
        if (entity is null) return NotFound();
        vm.AnhDaiDien = entity.AnhDaiDien;
        if (!ModelState.IsValid) return View("Form", vm);
        string? image = null;
        try { if (vm.FileAnh is not null) image = await files.LuuAnhAsync(vm.FileAnh, "lehoi"); }
        catch (InvalidOperationException ex) { ModelState.AddModelError("FileAnh", ex.Message); return View("Form", vm); }
        var oldImage = entity.AnhDaiDien;
        entity.TieuDe = vm.TieuDe.Trim(); entity.Slug = await service.TaoSlugAsync(vm.TieuDe, vm.MaLeHoi);
        entity.MaLoai = vm.MaLoai; entity.MoTaNgan = vm.MoTaNgan.Trim(); entity.NoiDung = vm.NoiDung;
        entity.ThoiGianToChuc = vm.ThoiGianToChuc; entity.DiaDiem = vm.DiaDiem; entity.YNghia = vm.YNghia;
        entity.NoiBat = vm.NoiBat; entity.TrangThai = vm.TrangThai;
        if (image is not null) entity.AnhDaiDien = image;
        if (vm.MaLeHoi == 0) db.Add(entity); else entity.NgayCapNhat = DateTime.UtcNow;
        try { await db.SaveChangesAsync(); } catch { files.Xoa(image); throw; }
        if (image is not null) files.Xoa(oldImage);
        TempData["Success"] = "Đã lưu lễ hội.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }
    [HttpPost] public async Task<IActionResult> Delete(int id)
    {
        var x = await db.LeHoi.Include(x => x.HinhAnhs).SingleOrDefaultAsync(x => x.MaLeHoi == id);
        if (x is null) return NotFound();
        var paths = x.HinhAnhs.Select(x => x.DuongDan).Append(x.AnhDaiDien).ToList();
        db.Remove(x); await db.SaveChangesAsync();
        foreach (var path in paths) files.Xoa(path);
        TempData["Success"] = "Đã xóa lễ hội và dữ liệu liên quan.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }
    [HttpPost, Produces("application/json")] public async Task<IActionResult> DoiTrangThai(int id)
    {
        var x = await db.LeHoi.FindAsync(id); if (x is null) return NotFound();
        x.TrangThai = !x.TrangThai; x.NgayCapNhat = DateTime.UtcNow; await db.SaveChangesAsync();
        return Json(new { value = x.TrangThai });
    }
    [HttpPost, Produces("application/json")] public async Task<IActionResult> DoiNoiBat(int id)
    {
        var x = await db.LeHoi.FindAsync(id); if (x is null) return NotFound();
        x.NoiBat = !x.NoiBat; x.NgayCapNhat = DateTime.UtcNow; await db.SaveChangesAsync();
        return Json(new { value = x.NoiBat });
    }
}
