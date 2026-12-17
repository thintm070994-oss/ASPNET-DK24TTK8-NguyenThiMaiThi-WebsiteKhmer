using System.ComponentModel.DataAnnotations;
using VanHoaLeHoiKhmer.Models;

namespace VanHoaLeHoiKhmer.ViewModels;

public class LeHoiListVM
{
    public List<LeHoi> DanhSach { get; set; } = [];
    public List<LoaiLeHoi> DanhSachLoai { get; set; } = [];
    public HashSet<int> YeuThichIds { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int? MaLoai { get; set; }
    public int Trang { get; set; } = 1;
    public int TongTrang { get; set; }
    public int TongSo { get; set; }
}
public class HomeVM
{
    public List<LeHoi> NoiBat { get; set; } = [];
    public List<LeHoi> MoiNhat { get; set; } = [];
    public List<LoaiLeHoi> CacLoai { get; set; } = [];
}
public class ChiTietVM
{
    public LeHoi LeHoi { get; set; } = null!;
    public bool DaYeuThich { get; set; }
}
public class LeHoiFormVM
{
    public int MaLeHoi { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập {0}."), StringLength(200, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Display(Name = "Tên lễ hội")] public string TieuDe { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn loại lễ hội."), Display(Name = "Loại lễ hội")] public int MaLoai { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập {0}."), StringLength(500, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Display(Name = "Mô tả ngắn")] public string MoTaNgan { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), Display(Name = "Nội dung")] public string NoiDung { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập {0}."), StringLength(150, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Display(Name = "Thời gian tổ chức")] public string ThoiGianToChuc { get; set; } = "";
    [StringLength(250, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Display(Name = "Địa điểm")] public string? DiaDiem { get; set; }
    [Display(Name = "Ý nghĩa")] public string? YNghia { get; set; }
    public string? AnhDaiDien { get; set; }
    public IFormFile? FileAnh { get; set; }
    [Display(Name = "Nổi bật")] public bool NoiBat { get; set; }
    [Display(Name = "Hiển thị")] public bool TrangThai { get; set; } = true;
    public List<LoaiLeHoi> CacLoai { get; set; } = [];
}
public class LoaiLeHoiVM
{
    public int MaLoai { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập {0}."), StringLength(100, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Display(Name = "Tên loại lễ hội")] public string TenLoai { get; set; } = "";
    [StringLength(500, ErrorMessage = "{0} không được vượt quá {1} ký tự."), Display(Name = "Mô tả")] public string? MoTa { get; set; }
    [Display(Name = "Hoạt động")] public bool TrangThai { get; set; } = true;
}
public record ThongKeItem(string Ten, int SoLuong);
public class DashboardVM
{
    public int TongLeHoi { get; set; }
    public int LeHoiHienThi { get; set; }
    public int TongLoai { get; set; }
    public int TongNguoiDung { get; set; }
    public int NguoiDungMoi30Ngay { get; set; }
    public int TongYeuThich { get; set; }
    public List<ThongKeItem> TopYeuThich { get; set; } = [];
    public List<ThongKeItem> LeHoiTheoLoai { get; set; } = [];
}
public class NguoiDungListVM
{
    public List<NguoiDung> DanhSach { get; set; } = [];
    public string? TuKhoa { get; set; }
    public int Trang { get; set; }
    public int TongTrang { get; set; }
}
