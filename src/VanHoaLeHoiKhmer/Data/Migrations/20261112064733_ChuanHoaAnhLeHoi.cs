using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VanHoaLeHoiKhmer.Data.Migrations;

/// <summary>Đổi ảnh seed cũ; giữ nguyên file và bản ghi ảnh do admin tải lên.</summary>
public partial class ChuanHoaAnhLeHoi : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DECLARE @Photos TABLE (Slug nvarchar(250), Path nvarchar(255), Caption nvarchar(250), IsCover bit);
            INSERT INTO @Photos VALUES
            (N'chol-chnam-thmay', N'/images/festivals/chol-chnam-thmay-1.jpg', N'Lên chùa làm lễ rước Đại lịch trong Tết Chol Chnam Thmay tại Campuchia.', 0),
            (N'chol-chnam-thmay', N'/images/festivals/chol-chnam-thmay-2.jpg', N'Người dân cầu nguyện tại chùa trong dịp Tết Khmer ở Campuchia.', 1),
            (N'sen-dolta', N'/images/festivals/sen-dolta-1.jpg', N'Đồng bào Khmer thực hiện nghi lễ trong dịp Sen Dolta.', 0),
            (N'sen-dolta', N'/images/festivals/sen-dolta-2.jpg', N'Cúng dường chư tăng trong lễ Sen Dolta của người Khmer Nam Bộ.', 1),
            (N'ok-om-bok', N'/images/festivals/ok-om-bok-1.jpg', N'Tái hiện nghi thức cúng trăng Ok Om Bok tại Làng Văn hóa – Du lịch các dân tộc Việt Nam.', 1),
            (N'ok-om-bok', N'/images/festivals/ok-om-bok-2.jpg', N'Nghi thức đút cốm dẹp trong hoạt động tái hiện lễ Ok Om Bok.', 0),
            (N'dua-ghe-ngo', N'/images/festivals/dua-ghe-ngo-1.jpg', N'Đua ghe ngo tại Phước Long năm 2025 – góc ảnh 1.', 0),
            (N'dua-ghe-ngo', N'/images/festivals/dua-ghe-ngo-2.jpg', N'Đua ghe ngo tại Phước Long năm 2025 – góc ảnh 2.', 1),
            (N'kathina', N'/images/festivals/kathina-1.jpg', N'Nghi lễ dâng y Kathina tại Làng Văn hóa – Du lịch các dân tộc Việt Nam.', 0),
            (N'kathina', N'/images/festivals/kathina-2.jpg', N'Chư tăng thực hiện nghi thức thọ y Kathina.', 1),
            (N'phat-dan', N'/images/festivals/phat-dan-1.jpg', N'Đại lễ Phật đản (Visak Bochea) tại Campuchia.', 1),
            (N'phat-dan', N'/images/festivals/phat-dan-2.jpg', N'Quang cảnh lễ Phật đản (Visak Bochea) tại Campuchia.', 0),
            (N'meak-bochea', N'/images/festivals/meak-bochea-1.jpg', N'Lễ Meak Bochea tại Oudong, tỉnh Kandal, Campuchia, ngày 02/02/2026.', 1),
            (N'meak-bochea', N'/images/festivals/meak-bochea-2.jpg', N'Lễ Meak Bochea tại Oudong, tỉnh Kandal, Campuchia, ngày 02/02/2026.', 0);
            DECLARE @Legacy TABLE (Id int PRIMARY KEY);
            INSERT INTO @Legacy
            SELECT l.MaLeHoi FROM LeHoi l
            WHERE l.Slug IN (SELECT Slug FROM @Photos)
            AND (l.AnhDaiDien LIKE N'/images/seed/%' OR EXISTS
                (SELECT 1 FROM HinhAnhLeHoi h WHERE h.MaLeHoi=l.MaLeHoi AND h.DuongDan LIKE N'/images/seed/%'));
            UPDATE l SET AnhDaiDien=p.Path FROM LeHoi l
            JOIN @Legacy old ON old.Id=l.MaLeHoi JOIN @Photos p ON p.Slug=l.Slug AND p.IsCover=1
            WHERE l.AnhDaiDien LIKE N'/images/seed/%' OR l.AnhDaiDien IS NULL;
            DELETE h FROM HinhAnhLeHoi h JOIN @Legacy old ON old.Id=h.MaLeHoi
            WHERE h.DuongDan LIKE N'/images/seed/%';
            INSERT INTO HinhAnhLeHoi (MaLeHoi,DuongDan,ChuThich,NgayTao)
            SELECT l.MaLeHoi,p.Path,p.Caption,GETUTCDATE() FROM LeHoi l
            JOIN @Legacy old ON old.Id=l.MaLeHoi JOIN @Photos p ON p.Slug=l.Slug
            WHERE NOT EXISTS(SELECT 1 FROM HinhAnhLeHoi h WHERE h.MaLeHoi=l.MaLeHoi AND h.DuongDan=p.Path);
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Giữ đường dẫn ảnh hiện có vì bộ ảnh cũ không còn được phân phối cùng dự án.
    }
}
