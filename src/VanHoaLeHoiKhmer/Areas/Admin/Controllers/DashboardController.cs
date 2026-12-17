using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Areas.Admin.Controllers;
public class DashboardController(AppDbContext db) : AdminController
{
    public async Task<IActionResult> Index() => View(new DashboardVM
    {
        TongLeHoi = await db.LeHoi.CountAsync(), LeHoiHienThi = await db.LeHoi.CountAsync(x => x.TrangThai),
        TongLoai = await db.LoaiLeHoi.CountAsync(), TongNguoiDung = await db.NguoiDung.CountAsync(x => x.VaiTro.TenVaiTro == "NguoiDung"),
        NguoiDungMoi30Ngay = await db.NguoiDung.CountAsync(x => x.VaiTro.TenVaiTro == "NguoiDung" && x.NgayTao >= DateTime.UtcNow.AddDays(-30)),
        TongYeuThich = await db.YeuThich.CountAsync(),
        TopYeuThich = await db.LeHoi.OrderByDescending(x => x.YeuThichs.Count).ThenBy(x => x.TieuDe).Take(5).Select(x => new ThongKeItem(x.TieuDe, x.YeuThichs.Count)).ToListAsync(),
        LeHoiTheoLoai = await db.LoaiLeHoi.OrderBy(x => x.TenLoai).Select(x => new ThongKeItem(x.TenLoai, x.LeHoiList.Count)).ToListAsync()
    });
}
