using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.Models;
using VanHoaLeHoiKhmer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Areas.Admin.Controllers;
public class HinhAnhController(AppDbContext db, IFileService files) : AdminController
{
    [HttpGet("/Admin/HinhAnh/{id:int}")]
    public async Task<IActionResult> Index(int id)
    {
        var x = await db.LeHoi.AsNoTracking().Include(x => x.HinhAnhs).SingleOrDefaultAsync(x => x.MaLeHoi == id);
        return x is null ? NotFound() : View(x);
    }
    [HttpPost, RequestSizeLimit(32 * 1024 * 1024)]
    public async Task<IActionResult> Upload(int id, List<IFormFile> fileAnhs, string? chuThich)
    {
        var festival = await db.LeHoi.Include(x => x.HinhAnhs).SingleOrDefaultAsync(x => x.MaLeHoi == id);
        if (festival is null) return NotFound();
        if (fileAnhs.Count is 0 or > 10 || chuThich?.Length > 250)
        { TempData["Error"] = "Chọn từ 1–10 ảnh, chú thích tối đa 250 ký tự."; return RedirectToAction(nameof(Index), new { id }); }
        var paths = new List<string>();
        try
        {
            foreach (var file in fileAnhs) await files.ValidateAsync(file);
            foreach (var file in fileAnhs)
            {
                var path = await files.LuuAnhAsync(file, "lehoi"); paths.Add(path);
                festival.HinhAnhs.Add(new HinhAnhLeHoi { DuongDan = path, ChuThich = chuThich });
            }
            await db.SaveChangesAsync(); TempData["Success"] = "Đã thêm ảnh vào thư viện.";
        }
        catch (InvalidOperationException ex) { foreach (var path in paths) files.Xoa(path); TempData["Error"] = ex.Message; }
        catch { foreach (var path in paths) files.Xoa(path); throw; }
        return RedirectToAction(nameof(Index), new { id });
    }
    [HttpPost] public async Task<IActionResult> Delete(int id)
    {
        var image = await db.HinhAnhLeHoi.FindAsync(id); if (image is null) return NotFound();
        var festivalId = image.MaLeHoi; var path = image.DuongDan;
        db.Remove(image); await db.SaveChangesAsync(); files.Xoa(path);
        TempData["Success"] = "Đã xóa ảnh.";
        return RedirectToAction(nameof(Index), new { id = festivalId });
    }
}
