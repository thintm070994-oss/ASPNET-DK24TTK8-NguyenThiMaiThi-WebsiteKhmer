using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VanHoaLeHoiKhmer.Data.Migrations;

public partial class BoThongTinBaoMatCu : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Xóa cột cũ nếu còn tồn tại; CSDL tạo mới đã không có các cột này.
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'dbo.NguoiDung', N'CauHoiBaoMat') IS NOT NULL
                ALTER TABLE [dbo].[NguoiDung] DROP COLUMN [CauHoiBaoMat];
            IF COL_LENGTH(N'dbo.NguoiDung', N'CauTraLoiBaoMatHash') IS NOT NULL
                ALTER TABLE [dbo].[NguoiDung] DROP COLUMN [CauTraLoiBaoMatHash];
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Migration khởi tạo hiện không có các cột cũ; không phục hồi dữ liệu đã loại bỏ.
    }
}
