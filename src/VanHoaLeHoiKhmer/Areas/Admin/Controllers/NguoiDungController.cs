using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Areas.Admin.Controllers;
public class NguoiDungController(AppDbContext db) : AdminController
{
    [HttpGet]
    public async Task<IActionResult> Index(string? tuKhoa, int trang = 1)
    {
        var q = db.NguoiDung.AsNoTracking().Include(x => x.VaiTro).AsQueryable();
        if (!string.IsNullOrWhiteSpace(tuKhoa)) q = q.Where(x => x.HoTen.Contains(tuKhoa) || x.Email.Contains(tuKhoa));
        var pages = (int)Math.Ceiling(await q.CountAsync() / 10d);
        trang = Math.Clamp(trang, 1, Math.Max(1, pages));
        return View(new NguoiDungListVM { DanhSach = await q.OrderByDescending(x => x.NgayTao).ThenByDescending(x => x.MaNguoiDung).Skip((trang - 1) * 10).Take(10).ToListAsync(), TuKhoa = tuKhoa, Trang = trang, TongTrang = pages });
    }
}
