using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.Models;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Services;

public interface ILeHoiService
{
    Task<LeHoiListVM> TimKiemAsync(string? tuKhoa, int? maLoai, int trang, bool admin = false);
    Task<LeHoi?> LayTheoSlugAsync(string slug);
    Task<string> TaoSlugAsync(string title, int? id = null);
}
public class LeHoiService(AppDbContext db) : ILeHoiService
{
    public async Task<LeHoiListVM> TimKiemAsync(string? tuKhoa, int? maLoai, int trang, bool admin = false)
    {
        var q = db.LeHoi.AsNoTracking().Include(x => x.LoaiLeHoi).AsQueryable();
        if (!admin) q = q.Where(x => x.TrangThai && x.LoaiLeHoi.TrangThai);
        if (!string.IsNullOrWhiteSpace(tuKhoa)) { tuKhoa = tuKhoa.Trim(); q = q.Where(x => x.TieuDe.Contains(tuKhoa) || x.MoTaNgan.Contains(tuKhoa)); }
        if (maLoai.HasValue) q = q.Where(x => x.MaLoai == maLoai);
        var count = await q.CountAsync();
        var pages = (int)Math.Ceiling(count / 9d);
        trang = Math.Clamp(trang, 1, Math.Max(1, pages));
        return new LeHoiListVM { TuKhoa = tuKhoa, MaLoai = maLoai, Trang = trang, TongSo = count, TongTrang = pages,
            DanhSach = await q.OrderByDescending(x => x.NgayTao).ThenByDescending(x => x.MaLeHoi).Skip((trang - 1) * 9).Take(9).ToListAsync(),
            DanhSachLoai = await db.LoaiLeHoi.AsNoTracking().Where(x => admin || x.TrangThai).OrderBy(x => x.TenLoai).ToListAsync() };
    }
    public Task<LeHoi?> LayTheoSlugAsync(string slug) => db.LeHoi.AsNoTracking().Include(x => x.LoaiLeHoi).Include(x => x.HinhAnhs)
        .SingleOrDefaultAsync(x => x.Slug == slug && x.TrangThai && x.LoaiLeHoi.TrangThai);
    public async Task<string> TaoSlugAsync(string title, int? id = null)
    {
        var normalized = title.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
        var plain = new string(normalized.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        var basis = Regex.Replace(plain, "[^a-z0-9]+", "-").Trim('-');
        if (basis.Length == 0) basis = "le-hoi";
        if (basis.Length > 220) basis = basis[..220].TrimEnd('-');
        var slug = basis; var n = 2;
        while (await db.LeHoi.AnyAsync(x => x.Slug == slug && x.MaLeHoi != id)) slug = $"{basis}-{n++}";
        return slug;
    }
}
