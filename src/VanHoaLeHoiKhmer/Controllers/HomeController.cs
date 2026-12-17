using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Controllers;
public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var q = db.LeHoi.AsNoTracking().Include(x => x.LoaiLeHoi).Where(x => x.TrangThai && x.LoaiLeHoi.TrangThai);
        return View(new HomeVM { NoiBat = await q.Where(x => x.NoiBat).OrderByDescending(x => x.NgayTao).ThenByDescending(x => x.MaLeHoi).Take(3).ToListAsync(),
            MoiNhat = await q.OrderByDescending(x => x.NgayTao).ThenByDescending(x => x.MaLeHoi).Take(6).ToListAsync(), CacLoai = await db.LoaiLeHoi.AsNoTracking().Where(x => x.TrangThai).ToListAsync() });
    }
    public IActionResult GioiThieu() => View();
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() { Response.StatusCode = 500; return View("Status", 500); }
    [HttpGet] public IActionResult Status(int code)
    {
        code = code is >= 400 and <= 599 ? code : 404;
        Response.StatusCode = code;
        return View(code);
    }
}
