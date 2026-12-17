using VanHoaLeHoiKhmer.Models;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<VaiTro> VaiTro => Set<VaiTro>();
    public DbSet<NguoiDung> NguoiDung => Set<NguoiDung>();
    public DbSet<LoaiLeHoi> LoaiLeHoi => Set<LoaiLeHoi>();
    public DbSet<LeHoi> LeHoi => Set<LeHoi>();
    public DbSet<HinhAnhLeHoi> HinhAnhLeHoi => Set<HinhAnhLeHoi>();
    public DbSet<YeuThich> YeuThich => Set<YeuThich>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveColumnType("datetime");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.ToTable("vai_tro", "dbo");
            entity.Property(x => x.MaVaiTro).HasColumnName("ma_vai_tro");
            entity.Property(x => x.TenVaiTro).HasColumnName("ten_vai_tro");
            entity.HasKey(x => x.MaVaiTro).HasName("pk_vai_tro");
            entity.HasIndex(x => x.TenVaiTro).IsUnique().HasDatabaseName("ux_vai_tro_ten_vai_tro");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.ToTable("nguoi_dung", "dbo");
            entity.Property(x => x.MaNguoiDung).HasColumnName("ma_nguoi_dung");
            entity.Property(x => x.HoTen).HasColumnName("ho_ten");
            entity.Property(x => x.Email).HasColumnName("email");
            entity.Property(x => x.MatKhauHash).HasColumnName("mat_khau_bam");
            entity.Property(x => x.SoDienThoai).HasColumnName("so_dien_thoai");
            entity.Property(x => x.AnhDaiDien).HasColumnName("duong_dan_anh_dai_dien");
            entity.Property(x => x.MaVaiTro).HasColumnName("ma_vai_tro");
            entity.Property(x => x.MaDatLaiMatKhau).HasColumnName("ma_dat_lai_mat_khau_bam");
            entity.Property(x => x.TrangThai).HasColumnName("dang_hoat_dong");
            entity.Property(x => x.NgayTao).HasColumnName("tao_luc_utc");
            entity.HasKey(x => x.MaNguoiDung).HasName("pk_nguoi_dung");
            entity.HasIndex(x => x.Email).IsUnique().HasDatabaseName("ux_nguoi_dung_email");
            entity.HasIndex(x => x.MaVaiTro).HasDatabaseName("ix_nguoi_dung_ma_vai_tro");
            entity.HasOne(x => x.VaiTro).WithMany(x => x.NguoiDungs)
                .HasForeignKey(x => x.MaVaiTro).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_nguoi_dung_vai_tro");
        });

        modelBuilder.Entity<LoaiLeHoi>(entity =>
        {
            entity.ToTable("loai_le_hoi", "dbo");
            entity.Property(x => x.MaLoai).HasColumnName("ma_loai_le_hoi");
            entity.Property(x => x.TenLoai).HasColumnName("ten_loai_le_hoi");
            entity.Property(x => x.MoTa).HasColumnName("mo_ta");
            entity.Property(x => x.TrangThai).HasColumnName("dang_hoat_dong");
            entity.HasKey(x => x.MaLoai).HasName("pk_loai_le_hoi");
            entity.HasIndex(x => x.TenLoai).IsUnique().HasDatabaseName("ux_loai_le_hoi_ten_loai_le_hoi");
        });

        modelBuilder.Entity<LeHoi>(entity =>
        {
            entity.ToTable("le_hoi", "dbo");
            entity.Property(x => x.MaLeHoi).HasColumnName("ma_le_hoi");
            entity.Property(x => x.TieuDe).HasColumnName("tieu_de");
            entity.Property(x => x.Slug).HasColumnName("slug");
            entity.Property(x => x.MaLoai).HasColumnName("ma_loai_le_hoi");
            entity.Property(x => x.MoTaNgan).HasColumnName("mo_ta_ngan");
            entity.Property(x => x.NoiDung).HasColumnName("noi_dung");
            entity.Property(x => x.ThoiGianToChuc).HasColumnName("thoi_gian_to_chuc");
            entity.Property(x => x.DiaDiem).HasColumnName("dia_diem");
            entity.Property(x => x.YNghia).HasColumnName("y_nghia");
            entity.Property(x => x.AnhDaiDien).HasColumnName("duong_dan_anh_dai_dien");
            entity.Property(x => x.NoiBat).HasColumnName("la_noi_bat");
            entity.Property(x => x.TrangThai).HasColumnName("dang_hien_thi");
            entity.Property(x => x.NgayTao).HasColumnName("tao_luc_utc");
            entity.Property(x => x.NgayCapNhat).HasColumnName("cap_nhat_luc_utc");
            entity.HasKey(x => x.MaLeHoi).HasName("pk_le_hoi");
            entity.HasIndex(x => x.Slug).IsUnique().HasDatabaseName("ux_le_hoi_slug");
            entity.HasIndex(x => x.MaLoai).HasDatabaseName("ix_le_hoi_ma_loai_le_hoi");
            entity.HasOne(x => x.LoaiLeHoi).WithMany(x => x.LeHoiList)
                .HasForeignKey(x => x.MaLoai).OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_le_hoi_loai_le_hoi");
        });

        modelBuilder.Entity<HinhAnhLeHoi>(entity =>
        {
            entity.ToTable("hinh_anh_le_hoi", "dbo");
            entity.Property(x => x.MaHinhAnh).HasColumnName("ma_hinh_anh");
            entity.Property(x => x.MaLeHoi).HasColumnName("ma_le_hoi");
            entity.Property(x => x.DuongDan).HasColumnName("duong_dan_tep");
            entity.Property(x => x.ChuThich).HasColumnName("chu_thich");
            entity.Property(x => x.NgayTao).HasColumnName("tao_luc_utc");
            entity.HasKey(x => x.MaHinhAnh).HasName("pk_hinh_anh_le_hoi");
            entity.HasIndex(x => x.MaLeHoi).HasDatabaseName("ix_hinh_anh_le_hoi_ma_le_hoi");
            entity.HasOne(x => x.LeHoi).WithMany(x => x.HinhAnhs)
                .HasForeignKey(x => x.MaLeHoi).OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_hinh_anh_le_hoi_le_hoi");
        });

        modelBuilder.Entity<YeuThich>(entity =>
        {
            entity.ToTable("yeu_thich", "dbo");
            entity.Property(x => x.MaNguoiDung).HasColumnName("ma_nguoi_dung");
            entity.Property(x => x.MaLeHoi).HasColumnName("ma_le_hoi");
            entity.Property(x => x.NgayTao).HasColumnName("tao_luc_utc");
            entity.HasKey(x => new { x.MaNguoiDung, x.MaLeHoi }).HasName("pk_yeu_thich");
            entity.HasIndex(x => x.MaLeHoi).HasDatabaseName("ix_yeu_thich_ma_le_hoi");
            entity.HasOne(x => x.LeHoi).WithMany(x => x.YeuThichs)
                .HasForeignKey(x => x.MaLeHoi).OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_yeu_thich_le_hoi");
            entity.HasOne(x => x.NguoiDung).WithMany(x => x.YeuThichs)
                .HasForeignKey(x => x.MaNguoiDung).OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_yeu_thich_nguoi_dung");
        });
    }
}
