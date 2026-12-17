using System.ComponentModel.DataAnnotations;

namespace VanHoaLeHoiKhmer.Models;

public class VaiTro
{
    public int MaVaiTro { get; set; }
    [MaxLength(50)] public string TenVaiTro { get; set; } = "";
    public ICollection<NguoiDung> NguoiDungs { get; set; } = [];
}
public class NguoiDung
{
    public int MaNguoiDung { get; set; }
    [MaxLength(100)] public string HoTen { get; set; } = "";
    [MaxLength(100)] public string Email { get; set; } = "";
    [MaxLength(255)] public string MatKhauHash { get; set; } = "";
    [MaxLength(15)] public string? SoDienThoai { get; set; }
    [MaxLength(255)] public string? AnhDaiDien { get; set; }
    public int MaVaiTro { get; set; }
    public VaiTro VaiTro { get; set; } = null!;
    [MaxLength(100)] public string? MaDatLaiMatKhau { get; set; }
    public bool TrangThai { get; set; } = true;
    public DateTime NgayTao { get; set; } = DateTime.UtcNow;
    public ICollection<YeuThich> YeuThichs { get; set; } = [];
}
public class LoaiLeHoi
{
    public int MaLoai { get; set; }
    [MaxLength(100)] public string TenLoai { get; set; } = "";
    [MaxLength(500)] public string? MoTa { get; set; }
    public bool TrangThai { get; set; } = true;
    public ICollection<LeHoi> LeHoiList { get; set; } = [];
}
public class LeHoi
{
    public int MaLeHoi { get; set; }
    [MaxLength(200)] public string TieuDe { get; set; } = "";
    [MaxLength(250)] public string Slug { get; set; } = "";
    public int MaLoai { get; set; }
    public LoaiLeHoi LoaiLeHoi { get; set; } = null!;
    [MaxLength(500)] public string MoTaNgan { get; set; } = "";
    public string NoiDung { get; set; } = "";
    [MaxLength(150)] public string ThoiGianToChuc { get; set; } = "";
    [MaxLength(250)] public string? DiaDiem { get; set; }
    public string? YNghia { get; set; }
    [MaxLength(255)] public string? AnhDaiDien { get; set; }
    public bool NoiBat { get; set; }
    public bool TrangThai { get; set; } = true;
    public DateTime NgayTao { get; set; } = DateTime.UtcNow;
    public DateTime? NgayCapNhat { get; set; }
    public ICollection<HinhAnhLeHoi> HinhAnhs { get; set; } = [];
    public ICollection<YeuThich> YeuThichs { get; set; } = [];
}
public class HinhAnhLeHoi
{
    public int MaHinhAnh { get; set; }
    public int MaLeHoi { get; set; }
    public LeHoi LeHoi { get; set; } = null!;
    [MaxLength(255)] public string DuongDan { get; set; } = "";
    [MaxLength(250)] public string? ChuThich { get; set; }
    public DateTime NgayTao { get; set; } = DateTime.UtcNow;
}
public class YeuThich
{
    public int MaNguoiDung { get; set; }
    public NguoiDung NguoiDung { get; set; } = null!;
    public int MaLeHoi { get; set; }
    public LeHoi LeHoi { get; set; } = null!;
    public DateTime NgayTao { get; set; } = DateTime.UtcNow;
}
