using System.Security.Claims;
using VanHoaLeHoiKhmer.Data;
using VanHoaLeHoiKhmer.Models;
using VanHoaLeHoiKhmer.Services;
using VanHoaLeHoiKhmer.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Controllers;
[Route("tai-khoan"), EnableRateLimiting("account")]
public class TaiKhoanController(ITaiKhoanService service, AppDbContext db, IPasswordHasher<NguoiDung> hasher, IFileService files) : Controller
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private Task DangNhapCookie(NguoiDung user) => HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
        service.TaoClaims(user), new AuthenticationProperties { IsPersistent = false });
    [HttpGet("dang-ky")]
    public IActionResult DangKy() => View(new DangKyVM());
    [HttpPost("dang-ky")]
    public async Task<IActionResult> DangKy(DangKyVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var error = await service.DangKyAsync(vm);
        if (error is not null) { ModelState.AddModelError("", error); return View(vm); }
        TempData["Success"] = "Đăng ký thành công. Vui lòng đăng nhập.";
        return RedirectToAction(nameof(DangNhap));
    }
    [HttpGet("dang-nhap")]
    public IActionResult DangNhap(string? returnUrl) => View(new DangNhapVM { ReturnUrl = returnUrl });
    [HttpPost("dang-nhap")]
    public async Task<IActionResult> DangNhap(DangNhapVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var (user, error) = await service.XacThucAsync(vm.Email, vm.MatKhau);
        if (user is null) { ModelState.AddModelError("", error!); return View(vm); }
        await DangNhapCookie(user);
        TempData["Success"] = "Đăng nhập thành công.";
        if (user.VaiTro.TenVaiTro == "Admin") return Redirect("/Admin");
        return Url.IsLocalUrl(vm.ReturnUrl) ? LocalRedirect(vm.ReturnUrl!) : RedirectToAction("Index", "Home");
    }
    [Authorize, HttpPost("dang-xuat")]
    public async Task<IActionResult> DangXuat()
    {
        var isAdmin = User.IsInRole("Admin");
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        TempData["Success"] = "Đã đăng xuất.";
        return isAdmin ? RedirectToAction(nameof(DangNhap)) : RedirectToAction("Index", "Home");
    }
    [HttpGet("quen-mat-khau")]
    public IActionResult QuenMatKhau() => View(new QuenMatKhauVM());
    [HttpPost("quen-mat-khau")]
    public async Task<IActionResult> QuenMatKhau(QuenMatKhauVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var token = await service.TaoTokenTheoEmailAsync(vm.Email);
        if (token is null)
        {
            ModelState.AddModelError("Email", "Không tìm thấy tài khoản đang hoạt động với email này.");
            return View(vm);
        }
        return RedirectToAction(nameof(DatLaiMatKhau), new { token });
    }
    [HttpGet("dat-lai-mat-khau")]
    public async Task<IActionResult> DatLaiMatKhau(string? token)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length != 64) return View("MaKhongHopLe");
        var hash = TaiKhoanService.DauVanTay(token);
        if (!await db.NguoiDung.AnyAsync(x => x.MaDatLaiMatKhau == hash && x.TrangThai)) return View("MaKhongHopLe");
        return View(new DatLaiMatKhauVM { Token = token });
    }
    [HttpPost("dat-lai-mat-khau")]
    public async Task<IActionResult> DatLaiMatKhau(DatLaiMatKhauVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        if (!await service.DatLaiAsync(vm.Token, vm.MatKhauMoi)) return View("MaKhongHopLe");
        TempData["Success"] = "Đặt lại mật khẩu thành công.";
        return RedirectToAction(nameof(DangNhap));
    }
    [Authorize, HttpGet("doi-mat-khau")]
    public IActionResult DoiMatKhau() => View(new DoiMatKhauVM());
    [Authorize, HttpPost("doi-mat-khau")]
    public async Task<IActionResult> DoiMatKhau(DoiMatKhauVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = await db.NguoiDung.Include(x => x.VaiTro).SingleAsync(x => x.MaNguoiDung == UserId);
        if (hasher.VerifyHashedPassword(user, user.MatKhauHash, vm.MatKhauCu) == PasswordVerificationResult.Failed)
            ModelState.AddModelError("MatKhauCu", "Mật khẩu hiện tại không đúng.");
        if (vm.MatKhauCu == vm.MatKhauMoi) ModelState.AddModelError("MatKhauMoi", "Mật khẩu mới phải khác mật khẩu hiện tại.");
        if (!ModelState.IsValid) return View(vm);
        user.MatKhauHash = hasher.HashPassword(user, vm.MatKhauMoi);
        user.MaDatLaiMatKhau = null;
        await db.SaveChangesAsync(); await DangNhapCookie(user);
        TempData["Success"] = "Đổi mật khẩu thành công.";
        return RedirectToAction(nameof(HoSo));
    }
    [Authorize, HttpGet("ho-so")]
    public async Task<IActionResult> HoSo()
    {
        var user = await db.NguoiDung.FindAsync(UserId);
        return View(new HoSoVM { HoTen = user!.HoTen, Email = user.Email, SoDienThoai = user.SoDienThoai, AnhDaiDien = user.AnhDaiDien });
    }
    [Authorize, HttpPost("ho-so")]
    public async Task<IActionResult> HoSo(HoSoVM vm)
    {
        var user = await db.NguoiDung.Include(x => x.VaiTro).SingleAsync(x => x.MaNguoiDung == UserId);
        vm.Email = user.Email; vm.AnhDaiDien = user.AnhDaiDien;
        if (!ModelState.IsValid) return View(vm);
        string? newImage = null;
        try { if (vm.FileAnh is not null) newImage = await files.LuuAnhAsync(vm.FileAnh, "hoso"); }
        catch (InvalidOperationException ex) { ModelState.AddModelError("FileAnh", ex.Message); return View(vm); }
        var old = user.AnhDaiDien;
        user.HoTen = vm.HoTen.Trim(); user.SoDienThoai = vm.SoDienThoai;
        if (newImage is not null) user.AnhDaiDien = newImage;
        try { await db.SaveChangesAsync(); } catch { files.Xoa(newImage); throw; }
        if (newImage is not null) files.Xoa(old);
        await DangNhapCookie(user);
        TempData["Success"] = "Đã cập nhật hồ sơ.";
        return RedirectToAction(nameof(HoSo));
    }
    [HttpGet("tu-choi")]
    public IActionResult TuChoi() { Response.StatusCode = 403; return View("~/Views/Home/Status.cshtml", 403); }
}
