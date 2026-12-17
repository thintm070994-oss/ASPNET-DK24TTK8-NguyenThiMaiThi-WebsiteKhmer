using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VanHoaLeHoiKhmer.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChuanHoaTenLuocDo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(name: "VaiTro", schema: "dbo", newName: "vai_tro", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "MaVaiTro", schema: "dbo", table: "vai_tro", newName: "ma_vai_tro");
            migrationBuilder.RenameColumn(name: "TenVaiTro", schema: "dbo", table: "vai_tro", newName: "ten_vai_tro");
            RenameConstraint(migrationBuilder, "PK_VaiTro", "pk_vai_tro");
            migrationBuilder.RenameIndex(name: "IX_VaiTro_TenVaiTro", schema: "dbo", table: "vai_tro", newName: "ux_vai_tro_ten_vai_tro");

            migrationBuilder.RenameTable(name: "NguoiDung", schema: "dbo", newName: "nguoi_dung", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "MaNguoiDung", schema: "dbo", table: "nguoi_dung", newName: "ma_nguoi_dung");
            migrationBuilder.RenameColumn(name: "HoTen", schema: "dbo", table: "nguoi_dung", newName: "ho_ten");
            migrationBuilder.RenameColumn(name: "Email", schema: "dbo", table: "nguoi_dung", newName: "email");
            migrationBuilder.RenameColumn(name: "MatKhauHash", schema: "dbo", table: "nguoi_dung", newName: "mat_khau_bam");
            migrationBuilder.RenameColumn(name: "SoDienThoai", schema: "dbo", table: "nguoi_dung", newName: "so_dien_thoai");
            migrationBuilder.RenameColumn(name: "AnhDaiDien", schema: "dbo", table: "nguoi_dung", newName: "duong_dan_anh_dai_dien");
            migrationBuilder.RenameColumn(name: "MaVaiTro", schema: "dbo", table: "nguoi_dung", newName: "ma_vai_tro");
            migrationBuilder.RenameColumn(name: "MaDatLaiMatKhau", schema: "dbo", table: "nguoi_dung", newName: "ma_dat_lai_mat_khau_bam");
            migrationBuilder.RenameColumn(name: "TrangThai", schema: "dbo", table: "nguoi_dung", newName: "dang_hoat_dong");
            migrationBuilder.RenameColumn(name: "NgayTao", schema: "dbo", table: "nguoi_dung", newName: "tao_luc_utc");
            RenameConstraint(migrationBuilder, "PK_NguoiDung", "pk_nguoi_dung");
            RenameConstraint(migrationBuilder, "FK_NguoiDung_VaiTro_MaVaiTro", "fk_nguoi_dung_vai_tro");
            migrationBuilder.RenameIndex(name: "IX_NguoiDung_Email", schema: "dbo", table: "nguoi_dung", newName: "ux_nguoi_dung_email");
            migrationBuilder.RenameIndex(name: "IX_NguoiDung_MaVaiTro", schema: "dbo", table: "nguoi_dung", newName: "ix_nguoi_dung_ma_vai_tro");

            migrationBuilder.RenameTable(name: "LoaiLeHoi", schema: "dbo", newName: "loai_le_hoi", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "MaLoai", schema: "dbo", table: "loai_le_hoi", newName: "ma_loai_le_hoi");
            migrationBuilder.RenameColumn(name: "TenLoai", schema: "dbo", table: "loai_le_hoi", newName: "ten_loai_le_hoi");
            migrationBuilder.RenameColumn(name: "MoTa", schema: "dbo", table: "loai_le_hoi", newName: "mo_ta");
            migrationBuilder.RenameColumn(name: "TrangThai", schema: "dbo", table: "loai_le_hoi", newName: "dang_hoat_dong");
            RenameConstraint(migrationBuilder, "PK_LoaiLeHoi", "pk_loai_le_hoi");
            migrationBuilder.RenameIndex(name: "IX_LoaiLeHoi_TenLoai", schema: "dbo", table: "loai_le_hoi", newName: "ux_loai_le_hoi_ten_loai_le_hoi");

            migrationBuilder.RenameTable(name: "LeHoi", schema: "dbo", newName: "le_hoi", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "MaLeHoi", schema: "dbo", table: "le_hoi", newName: "ma_le_hoi");
            migrationBuilder.RenameColumn(name: "TieuDe", schema: "dbo", table: "le_hoi", newName: "tieu_de");
            migrationBuilder.RenameColumn(name: "Slug", schema: "dbo", table: "le_hoi", newName: "slug");
            migrationBuilder.RenameColumn(name: "MaLoai", schema: "dbo", table: "le_hoi", newName: "ma_loai_le_hoi");
            migrationBuilder.RenameColumn(name: "MoTaNgan", schema: "dbo", table: "le_hoi", newName: "mo_ta_ngan");
            migrationBuilder.RenameColumn(name: "NoiDung", schema: "dbo", table: "le_hoi", newName: "noi_dung");
            migrationBuilder.RenameColumn(name: "ThoiGianToChuc", schema: "dbo", table: "le_hoi", newName: "thoi_gian_to_chuc");
            migrationBuilder.RenameColumn(name: "DiaDiem", schema: "dbo", table: "le_hoi", newName: "dia_diem");
            migrationBuilder.RenameColumn(name: "YNghia", schema: "dbo", table: "le_hoi", newName: "y_nghia");
            migrationBuilder.RenameColumn(name: "AnhDaiDien", schema: "dbo", table: "le_hoi", newName: "duong_dan_anh_dai_dien");
            migrationBuilder.RenameColumn(name: "NoiBat", schema: "dbo", table: "le_hoi", newName: "la_noi_bat");
            migrationBuilder.RenameColumn(name: "TrangThai", schema: "dbo", table: "le_hoi", newName: "dang_hien_thi");
            migrationBuilder.RenameColumn(name: "NgayTao", schema: "dbo", table: "le_hoi", newName: "tao_luc_utc");
            migrationBuilder.RenameColumn(name: "NgayCapNhat", schema: "dbo", table: "le_hoi", newName: "cap_nhat_luc_utc");
            RenameConstraint(migrationBuilder, "PK_LeHoi", "pk_le_hoi");
            RenameConstraint(migrationBuilder, "FK_LeHoi_LoaiLeHoi_MaLoai", "fk_le_hoi_loai_le_hoi");
            migrationBuilder.RenameIndex(name: "IX_LeHoi_Slug", schema: "dbo", table: "le_hoi", newName: "ux_le_hoi_slug");
            migrationBuilder.RenameIndex(name: "IX_LeHoi_MaLoai", schema: "dbo", table: "le_hoi", newName: "ix_le_hoi_ma_loai_le_hoi");

            migrationBuilder.RenameTable(name: "HinhAnhLeHoi", schema: "dbo", newName: "hinh_anh_le_hoi", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "MaHinhAnh", schema: "dbo", table: "hinh_anh_le_hoi", newName: "ma_hinh_anh");
            migrationBuilder.RenameColumn(name: "MaLeHoi", schema: "dbo", table: "hinh_anh_le_hoi", newName: "ma_le_hoi");
            migrationBuilder.RenameColumn(name: "DuongDan", schema: "dbo", table: "hinh_anh_le_hoi", newName: "duong_dan_tep");
            migrationBuilder.RenameColumn(name: "ChuThich", schema: "dbo", table: "hinh_anh_le_hoi", newName: "chu_thich");
            migrationBuilder.RenameColumn(name: "NgayTao", schema: "dbo", table: "hinh_anh_le_hoi", newName: "tao_luc_utc");
            RenameConstraint(migrationBuilder, "PK_HinhAnhLeHoi", "pk_hinh_anh_le_hoi");
            RenameConstraint(migrationBuilder, "FK_HinhAnhLeHoi_LeHoi_MaLeHoi", "fk_hinh_anh_le_hoi_le_hoi");
            migrationBuilder.RenameIndex(name: "IX_HinhAnhLeHoi_MaLeHoi", schema: "dbo", table: "hinh_anh_le_hoi", newName: "ix_hinh_anh_le_hoi_ma_le_hoi");

            migrationBuilder.RenameTable(name: "YeuThich", schema: "dbo", newName: "yeu_thich", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "MaNguoiDung", schema: "dbo", table: "yeu_thich", newName: "ma_nguoi_dung");
            migrationBuilder.RenameColumn(name: "MaLeHoi", schema: "dbo", table: "yeu_thich", newName: "ma_le_hoi");
            migrationBuilder.RenameColumn(name: "NgayTao", schema: "dbo", table: "yeu_thich", newName: "tao_luc_utc");
            RenameConstraint(migrationBuilder, "PK_YeuThich", "pk_yeu_thich");
            RenameConstraint(migrationBuilder, "FK_YeuThich_LeHoi_MaLeHoi", "fk_yeu_thich_le_hoi");
            RenameConstraint(migrationBuilder, "FK_YeuThich_NguoiDung_MaNguoiDung", "fk_yeu_thich_nguoi_dung");
            migrationBuilder.RenameIndex(name: "IX_YeuThich_MaLeHoi", schema: "dbo", table: "yeu_thich", newName: "ix_yeu_thich_ma_le_hoi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(name: "vai_tro", schema: "dbo", newName: "VaiTro", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "ma_vai_tro", schema: "dbo", table: "VaiTro", newName: "MaVaiTro");
            migrationBuilder.RenameColumn(name: "ten_vai_tro", schema: "dbo", table: "VaiTro", newName: "TenVaiTro");
            RenameConstraint(migrationBuilder, "pk_vai_tro", "PK_VaiTro");
            migrationBuilder.RenameIndex(name: "ux_vai_tro_ten_vai_tro", schema: "dbo", table: "VaiTro", newName: "IX_VaiTro_TenVaiTro");

            migrationBuilder.RenameTable(name: "nguoi_dung", schema: "dbo", newName: "NguoiDung", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "ma_nguoi_dung", schema: "dbo", table: "NguoiDung", newName: "MaNguoiDung");
            migrationBuilder.RenameColumn(name: "ho_ten", schema: "dbo", table: "NguoiDung", newName: "HoTen");
            migrationBuilder.RenameColumn(name: "email", schema: "dbo", table: "NguoiDung", newName: "Email");
            migrationBuilder.RenameColumn(name: "mat_khau_bam", schema: "dbo", table: "NguoiDung", newName: "MatKhauHash");
            migrationBuilder.RenameColumn(name: "so_dien_thoai", schema: "dbo", table: "NguoiDung", newName: "SoDienThoai");
            migrationBuilder.RenameColumn(name: "duong_dan_anh_dai_dien", schema: "dbo", table: "NguoiDung", newName: "AnhDaiDien");
            migrationBuilder.RenameColumn(name: "ma_vai_tro", schema: "dbo", table: "NguoiDung", newName: "MaVaiTro");
            migrationBuilder.RenameColumn(name: "ma_dat_lai_mat_khau_bam", schema: "dbo", table: "NguoiDung", newName: "MaDatLaiMatKhau");
            migrationBuilder.RenameColumn(name: "dang_hoat_dong", schema: "dbo", table: "NguoiDung", newName: "TrangThai");
            migrationBuilder.RenameColumn(name: "tao_luc_utc", schema: "dbo", table: "NguoiDung", newName: "NgayTao");
            RenameConstraint(migrationBuilder, "pk_nguoi_dung", "PK_NguoiDung");
            RenameConstraint(migrationBuilder, "fk_nguoi_dung_vai_tro", "FK_NguoiDung_VaiTro_MaVaiTro");
            migrationBuilder.RenameIndex(name: "ux_nguoi_dung_email", schema: "dbo", table: "NguoiDung", newName: "IX_NguoiDung_Email");
            migrationBuilder.RenameIndex(name: "ix_nguoi_dung_ma_vai_tro", schema: "dbo", table: "NguoiDung", newName: "IX_NguoiDung_MaVaiTro");

            migrationBuilder.RenameTable(name: "loai_le_hoi", schema: "dbo", newName: "LoaiLeHoi", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "ma_loai_le_hoi", schema: "dbo", table: "LoaiLeHoi", newName: "MaLoai");
            migrationBuilder.RenameColumn(name: "ten_loai_le_hoi", schema: "dbo", table: "LoaiLeHoi", newName: "TenLoai");
            migrationBuilder.RenameColumn(name: "mo_ta", schema: "dbo", table: "LoaiLeHoi", newName: "MoTa");
            migrationBuilder.RenameColumn(name: "dang_hoat_dong", schema: "dbo", table: "LoaiLeHoi", newName: "TrangThai");
            RenameConstraint(migrationBuilder, "pk_loai_le_hoi", "PK_LoaiLeHoi");
            migrationBuilder.RenameIndex(name: "ux_loai_le_hoi_ten_loai_le_hoi", schema: "dbo", table: "LoaiLeHoi", newName: "IX_LoaiLeHoi_TenLoai");

            migrationBuilder.RenameTable(name: "le_hoi", schema: "dbo", newName: "LeHoi", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "ma_le_hoi", schema: "dbo", table: "LeHoi", newName: "MaLeHoi");
            migrationBuilder.RenameColumn(name: "tieu_de", schema: "dbo", table: "LeHoi", newName: "TieuDe");
            migrationBuilder.RenameColumn(name: "slug", schema: "dbo", table: "LeHoi", newName: "Slug");
            migrationBuilder.RenameColumn(name: "ma_loai_le_hoi", schema: "dbo", table: "LeHoi", newName: "MaLoai");
            migrationBuilder.RenameColumn(name: "mo_ta_ngan", schema: "dbo", table: "LeHoi", newName: "MoTaNgan");
            migrationBuilder.RenameColumn(name: "noi_dung", schema: "dbo", table: "LeHoi", newName: "NoiDung");
            migrationBuilder.RenameColumn(name: "thoi_gian_to_chuc", schema: "dbo", table: "LeHoi", newName: "ThoiGianToChuc");
            migrationBuilder.RenameColumn(name: "dia_diem", schema: "dbo", table: "LeHoi", newName: "DiaDiem");
            migrationBuilder.RenameColumn(name: "y_nghia", schema: "dbo", table: "LeHoi", newName: "YNghia");
            migrationBuilder.RenameColumn(name: "duong_dan_anh_dai_dien", schema: "dbo", table: "LeHoi", newName: "AnhDaiDien");
            migrationBuilder.RenameColumn(name: "la_noi_bat", schema: "dbo", table: "LeHoi", newName: "NoiBat");
            migrationBuilder.RenameColumn(name: "dang_hien_thi", schema: "dbo", table: "LeHoi", newName: "TrangThai");
            migrationBuilder.RenameColumn(name: "tao_luc_utc", schema: "dbo", table: "LeHoi", newName: "NgayTao");
            migrationBuilder.RenameColumn(name: "cap_nhat_luc_utc", schema: "dbo", table: "LeHoi", newName: "NgayCapNhat");
            RenameConstraint(migrationBuilder, "pk_le_hoi", "PK_LeHoi");
            RenameConstraint(migrationBuilder, "fk_le_hoi_loai_le_hoi", "FK_LeHoi_LoaiLeHoi_MaLoai");
            migrationBuilder.RenameIndex(name: "ux_le_hoi_slug", schema: "dbo", table: "LeHoi", newName: "IX_LeHoi_Slug");
            migrationBuilder.RenameIndex(name: "ix_le_hoi_ma_loai_le_hoi", schema: "dbo", table: "LeHoi", newName: "IX_LeHoi_MaLoai");

            migrationBuilder.RenameTable(name: "hinh_anh_le_hoi", schema: "dbo", newName: "HinhAnhLeHoi", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "ma_hinh_anh", schema: "dbo", table: "HinhAnhLeHoi", newName: "MaHinhAnh");
            migrationBuilder.RenameColumn(name: "ma_le_hoi", schema: "dbo", table: "HinhAnhLeHoi", newName: "MaLeHoi");
            migrationBuilder.RenameColumn(name: "duong_dan_tep", schema: "dbo", table: "HinhAnhLeHoi", newName: "DuongDan");
            migrationBuilder.RenameColumn(name: "chu_thich", schema: "dbo", table: "HinhAnhLeHoi", newName: "ChuThich");
            migrationBuilder.RenameColumn(name: "tao_luc_utc", schema: "dbo", table: "HinhAnhLeHoi", newName: "NgayTao");
            RenameConstraint(migrationBuilder, "pk_hinh_anh_le_hoi", "PK_HinhAnhLeHoi");
            RenameConstraint(migrationBuilder, "fk_hinh_anh_le_hoi_le_hoi", "FK_HinhAnhLeHoi_LeHoi_MaLeHoi");
            migrationBuilder.RenameIndex(name: "ix_hinh_anh_le_hoi_ma_le_hoi", schema: "dbo", table: "HinhAnhLeHoi", newName: "IX_HinhAnhLeHoi_MaLeHoi");

            migrationBuilder.RenameTable(name: "yeu_thich", schema: "dbo", newName: "YeuThich", newSchema: "dbo");
            migrationBuilder.RenameColumn(name: "ma_nguoi_dung", schema: "dbo", table: "YeuThich", newName: "MaNguoiDung");
            migrationBuilder.RenameColumn(name: "ma_le_hoi", schema: "dbo", table: "YeuThich", newName: "MaLeHoi");
            migrationBuilder.RenameColumn(name: "tao_luc_utc", schema: "dbo", table: "YeuThich", newName: "NgayTao");
            RenameConstraint(migrationBuilder, "pk_yeu_thich", "PK_YeuThich");
            RenameConstraint(migrationBuilder, "fk_yeu_thich_le_hoi", "FK_YeuThich_LeHoi_MaLeHoi");
            RenameConstraint(migrationBuilder, "fk_yeu_thich_nguoi_dung", "FK_YeuThich_NguoiDung_MaNguoiDung");
            migrationBuilder.RenameIndex(name: "ix_yeu_thich_ma_le_hoi", schema: "dbo", table: "YeuThich", newName: "IX_YeuThich_MaLeHoi");
        }

        // SQL Server renames the primary key's backing index together with the constraint.
        private static void RenameConstraint(MigrationBuilder migrationBuilder, string oldName, string newName)
        {
            migrationBuilder.Sql($"EXEC sys.sp_rename N'[dbo].[{oldName}]', N'{newName}', N'OBJECT';");
        }
    }
}
