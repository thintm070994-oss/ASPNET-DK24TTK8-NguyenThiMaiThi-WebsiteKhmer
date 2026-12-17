using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VanHoaLeHoiKhmer.Data.Migrations;

public partial class ChuanHoaKieuNgayGio : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Áp dụng được cho cả CSDL đã tồn tại và CSDL mới dùng migration khởi tạo đã chuẩn hóa.
        migrationBuilder.Sql("""
            ALTER TABLE [NguoiDung] ALTER COLUMN [NgayTao] datetime NOT NULL;
            ALTER TABLE [LeHoi] ALTER COLUMN [NgayTao] datetime NOT NULL;
            ALTER TABLE [LeHoi] ALTER COLUMN [NgayCapNhat] datetime NULL;
            ALTER TABLE [HinhAnhLeHoi] ALTER COLUMN [NgayTao] datetime NOT NULL;
            ALTER TABLE [YeuThich] ALTER COLUMN [NgayTao] datetime NOT NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Migration khởi tạo cũng dùng datetime nên giữ nguyên kiểu khi lùi phiên bản.
    }
}
