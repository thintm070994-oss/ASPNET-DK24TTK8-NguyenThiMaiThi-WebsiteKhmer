using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.Models;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Services;

public interface ITaiKhoanService
{
    Task<string?> DangKyAsync(DangKyVM vm);
    Task<(NguoiDung? User, string? Loi)> XacThucAsync(string email, string password);
    Task<string?> TaoTokenTheoEmailAsync(string email);
    Task<bool> DatLaiAsync(string token, string password);
    ClaimsPrincipal TaoClaims(NguoiDung user);
}
public class TaiKhoanService(AppDbContext db, IPasswordHasher<NguoiDung> hasher) : ITaiKhoanService
{
    public static string ChuanHoa(string value) => value.Trim().Normalize().ToLowerInvariant();
    public static string DauVanTay(string hash) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(hash)));
    public async Task<string?> DangKyAsync(DangKyVM vm)
    {
        var email = ChuanHoa(vm.Email);
        if (await db.NguoiDung.AnyAsync(x => x.Email == email)) return "Email đã được sử dụng.";
        if (string.IsNullOrWhiteSpace(vm.HoTen)) return "Vui lòng nhập đầy đủ thông tin.";
        var user = new NguoiDung { HoTen = vm.HoTen.Trim(), Email = email,
            MaVaiTro = await db.VaiTro.Where(x => x.TenVaiTro == "NguoiDung").Select(x => x.MaVaiTro).SingleAsync() };
        user.MatKhauHash = hasher.HashPassword(user, vm.MatKhau);
        db.Add(user);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 }) { return "Email đã được sử dụng."; }
        return null;
    }
    public async Task<(NguoiDung? User, string? Loi)> XacThucAsync(string email, string password)
    {
        var user = await db.NguoiDung.Include(x => x.VaiTro).SingleOrDefaultAsync(x => x.Email == ChuanHoa(email));
        if (user is null) return (null, "Email hoặc mật khẩu không đúng.");
        if (!user.TrangThai) return (null, "Tài khoản đã bị khóa.");
        var result = hasher.VerifyHashedPassword(user, user.MatKhauHash, password);
        if (result == PasswordVerificationResult.Failed)
        {
            return (null, "Email hoặc mật khẩu không đúng.");
        }
        if (result == PasswordVerificationResult.SuccessRehashNeeded) user.MatKhauHash = hasher.HashPassword(user, password);
        await db.SaveChangesAsync();
        return (user, null);
    }
    public async Task<string?> TaoTokenTheoEmailAsync(string email)
    {
        var user = await db.NguoiDung.SingleOrDefaultAsync(x => x.Email == ChuanHoa(email));
        if (user is null || !user.TrangThai) return null;
        // Luồng đơn giản theo yêu cầu: email tồn tại được chuyển thẳng sang đặt lại mật khẩu.
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        // Lưu mã băm, URL giữ token gốc. Không thể lấy token sử dụng được từ CSDL.
        user.MaDatLaiMatKhau = DauVanTay(token);
        await db.SaveChangesAsync();
        return token;
    }
    public async Task<bool> DatLaiAsync(string token, string password)
    {
        var hash = DauVanTay(token);
        var user = await db.NguoiDung.AsNoTracking().SingleOrDefaultAsync(x => x.MaDatLaiMatKhau == hash && x.TrangThai);
        if (user is null) return false;
        var passwordHash = hasher.HashPassword(user, password);
        // Cập nhật có điều kiện: hai request đồng thời cũng chỉ dùng token được một lần.
        return await db.NguoiDung.Where(x => x.MaNguoiDung == user.MaNguoiDung && x.MaDatLaiMatKhau == hash && x.TrangThai)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.MatKhauHash, passwordHash)
                .SetProperty(x => x.MaDatLaiMatKhau, (string?)null)) == 1;
    }
    public ClaimsPrincipal TaoClaims(NguoiDung user) => new(new ClaimsIdentity(new Claim[] {
        new(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()), new(ClaimTypes.Name, user.HoTen),
        new(ClaimTypes.Email, user.Email), new(ClaimTypes.Role, user.VaiTro.TenVaiTro), new("SecurityStamp", DauVanTay(user.MatKhauHash))
    }, CookieAuthenticationDefaults.AuthenticationScheme));
}
public class CookieValidationEvents(AppDbContext db) : CookieAuthenticationEvents
{
    private static bool IsAjax(HttpRequest request) => request.Headers.XRequestedWith == "XMLHttpRequest" || request.Path == "/yeu-thich/chuyen-doi";
    public override Task RedirectToLogin(RedirectContext<CookieAuthenticationOptions> context)
    {
        if (IsAjax(context.Request)) { context.Response.StatusCode = 401; return Task.CompletedTask; }
        return base.RedirectToLogin(context);
    }
    public override Task RedirectToAccessDenied(RedirectContext<CookieAuthenticationOptions> context)
    {
        if (IsAjax(context.Request)) { context.Response.StatusCode = 403; return Task.CompletedTask; }
        return base.RedirectToAccessDenied(context);
    }
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = int.TryParse(id, out var key) ? await db.NguoiDung.AsNoTracking().Include(x => x.VaiTro).SingleOrDefaultAsync(x => x.MaNguoiDung == key) : null;
        if (user is null || !user.TrangThai || context.Principal?.FindFirstValue("SecurityStamp") != TaiKhoanService.DauVanTay(user.MatKhauHash)
            || context.Principal.FindFirstValue(ClaimTypes.Role) != user.VaiTro.TenVaiTro)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
        else if (context.Properties.IsPersistent)
        {
            // Chuyển cookie "ghi nhớ" đã cấp trước đây thành cookie phiên.
            context.Properties.IsPersistent = false;
            context.ShouldRenew = true;
        }
    }
}
