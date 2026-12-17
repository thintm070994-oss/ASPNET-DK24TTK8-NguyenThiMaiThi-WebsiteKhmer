using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VanHoaLeHoiKhmer.Data.Migrations;

public partial class DonGianHoaTaiKhoan : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DECLARE @sql nvarchar(max) = N'';
            SELECT @sql += N'ALTER TABLE [dbo].[NguoiDung] DROP CONSTRAINT ' + QUOTENAME(d.name) + N';'
            FROM sys.default_constraints d
            JOIN sys.columns c ON c.object_id=d.parent_object_id AND c.column_id=d.parent_column_id
            WHERE c.object_id=OBJECT_ID(N'dbo.NguoiDung')
              AND c.name IN (N'HanMaDatLai', N'SoLanDangNhapSai', N'KhoaDenNgay');
            EXEC sp_executesql @sql;
            IF COL_LENGTH(N'dbo.NguoiDung', N'HanMaDatLai') IS NOT NULL
                ALTER TABLE [dbo].[NguoiDung] DROP COLUMN [HanMaDatLai];
            IF COL_LENGTH(N'dbo.NguoiDung', N'SoLanDangNhapSai') IS NOT NULL
                ALTER TABLE [dbo].[NguoiDung] DROP COLUMN [SoLanDangNhapSai];
            IF COL_LENGTH(N'dbo.NguoiDung', N'KhoaDenNgay') IS NOT NULL
                ALTER TABLE [dbo].[NguoiDung] DROP COLUMN [KhoaDenNgay];
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Cấu trúc khởi tạo không còn các cột này nên không phục hồi khi lùi phiên bản.
    }
}
