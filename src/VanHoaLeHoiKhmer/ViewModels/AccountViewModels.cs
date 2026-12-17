using System.ComponentModel.DataAnnotations;

namespace VanHoaLeHoiKhmer.ViewModels;

public static class BaoMat
{
    public const string MatKhauPattern = @"^(?=.*\p{L})(?=.*\d).{8,100}$";
}
public class DangNhapVM
{
    [Required(ErrorMessage = "Vui lòng nhập email."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(100, ErrorMessage = "{0} không được vượt quá {1} ký tự.")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu."), DataType(DataType.Password)] public string MatKhau { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
public class DangKyVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên."), StringLength(100, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Display(Name = "Họ tên")] public string HoTen { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(100, ErrorMessage = "{0} không được vượt quá {1} ký tự.")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), RegularExpression(BaoMat.MatKhauPattern, ErrorMessage = "Mật khẩu từ 8–100 ký tự, có chữ và số."), DataType(DataType.Password), Display(Name = "Mật khẩu")] public string MatKhau { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), Compare(nameof(MatKhau), ErrorMessage = "Mật khẩu nhập lại không khớp."), DataType(DataType.Password), Display(Name = "Nhập lại mật khẩu")] public string XacNhanMatKhau { get; set; } = "";
}
public class QuenMatKhauVM
{
    [Required(ErrorMessage = "Vui lòng nhập {0}."), EmailAddress(ErrorMessage = "Email không đúng định dạng."), StringLength(100, ErrorMessage = "{0} không được vượt quá {1} ký tự.")] public string Email { get; set; } = "";
}
public class DatLaiMatKhauVM
{
    [Required(ErrorMessage = "Vui lòng nhập {0}.")] public string Token { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), RegularExpression(BaoMat.MatKhauPattern, ErrorMessage = "Mật khẩu từ 8–100 ký tự, có chữ và số."), DataType(DataType.Password), Display(Name = "Mật khẩu mới")] public string MatKhauMoi { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), Compare(nameof(MatKhauMoi), ErrorMessage = "Mật khẩu nhập lại không khớp."), DataType(DataType.Password), Display(Name = "Nhập lại mật khẩu")] public string XacNhanMatKhau { get; set; } = "";
}
public class DoiMatKhauVM
{
    [Required(ErrorMessage = "Vui lòng nhập {0}."), DataType(DataType.Password), Display(Name = "Mật khẩu hiện tại")] public string MatKhauCu { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), RegularExpression(BaoMat.MatKhauPattern, ErrorMessage = "Mật khẩu từ 8–100 ký tự, có chữ và số."), DataType(DataType.Password), Display(Name = "Mật khẩu mới")] public string MatKhauMoi { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), Compare(nameof(MatKhauMoi), ErrorMessage = "Mật khẩu nhập lại không khớp."), DataType(DataType.Password), Display(Name = "Nhập lại mật khẩu")] public string XacNhanMatKhau { get; set; } = "";
}
public class HoSoVM
{
    [Required(ErrorMessage = "Vui lòng nhập {0}."), StringLength(100, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Display(Name = "Họ tên")] public string HoTen { get; set; } = "";
    public string? Email { get; set; }
    [StringLength(15, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Phone(ErrorMessage = "Số điện thoại không hợp lệ."), Display(Name = "Số điện thoại")] public string? SoDienThoai { get; set; }
    public string? AnhDaiDien { get; set; }
    public IFormFile? FileAnh { get; set; }
}
