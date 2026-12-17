using System.Security.Claims;
using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.Services;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Controllers;
[Route("le-hoi")]
public class LeHoiController(ILeHoiService service, AppDbContext db) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? tuKhoa, int? maLoai, int trang = 1)
    {
        var vm = await service.TimKiemAsync(tuKhoa, maLoai, trang);
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            vm.YeuThichIds = (await db.YeuThich.Where(x => x.MaNguoiDung == id).Select(x => x.MaLeHoi).ToListAsync()).ToHashSet();
        return View(vm);
    }
    [HttpGet("{slug}")]
    public async Task<IActionResult> ChiTiet(string slug)
    {
        var festival = await service.LayTheoSlugAsync(slug);
        if (festival is null) return NotFound();
        var saved = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) && await db.YeuThich.AnyAsync(x => x.MaNguoiDung == id && x.MaLeHoi == festival.MaLeHoi);
        return View(new ChiTietVM { LeHoi = festival, DaYeuThich = saved });
    }
}
