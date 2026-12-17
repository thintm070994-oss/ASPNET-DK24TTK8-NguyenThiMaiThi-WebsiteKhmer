using System.Security.Claims;
using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.Models;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Controllers;
[Authorize, Route("yeu-thich")]
public class YeuThichController(AppDbContext db) : Controller
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var saved = await db.YeuThich.AsNoTracking().Include(x => x.LeHoi).ThenInclude(x => x.LoaiLeHoi)
            .Where(x => x.MaNguoiDung == UserId && x.LeHoi.TrangThai && x.LeHoi.LoaiLeHoi.TrangThai)
            .OrderByDescending(x => x.NgayTao).ToListAsync();
        var items = saved.Select(x => x.LeHoi).ToList();
        return View(new LeHoiListVM { DanhSach = items, YeuThichIds = items.Select(x => x.MaLeHoi).ToHashSet() });
    }
    [HttpPost("chuyen-doi"), Produces("application/json")]
    public async Task<IActionResult> ChuyenDoi(int maLeHoi)
    {
        if (!await db.LeHoi.AnyAsync(x => x.MaLeHoi == maLeHoi && x.TrangThai && x.LoaiLeHoi.TrangThai)) return NotFound();
        var item = await db.YeuThich.FindAsync(UserId, maLeHoi);
        var saved = item is null;
        if (saved) db.Add(new YeuThich { MaNguoiDung = UserId, MaLeHoi = maLeHoi }); else db.Remove(item!);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 }) { saved = true; }
        catch (DbUpdateConcurrencyException) when (!saved)
        {
            saved = await db.YeuThich.AsNoTracking().AnyAsync(x => x.MaNguoiDung == UserId && x.MaLeHoi == maLeHoi);
        }
        return Json(new { daYeuThich = saved });
    }
}
