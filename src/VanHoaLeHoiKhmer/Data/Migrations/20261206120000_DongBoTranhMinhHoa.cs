using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace VanHoaLeHoiKhmer.Data.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261206120000_DongBoTranhMinhHoa")]
public sealed class DongBoTranhMinhHoa : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => UpdateImages(migrationBuilder, rollback: false);

    protected override void Down(MigrationBuilder migrationBuilder) => UpdateImages(migrationBuilder, rollback: true);

    private static void UpdateImages(MigrationBuilder migrationBuilder, bool rollback)
    {
        var (previousPath, nextPath, previousCaption, nextCaption) = rollback
            ? ("IllustrationPath", "PhotoPath", "IllustrationCaption", "PhotoCaption")
            : ("PhotoPath", "IllustrationPath", "PhotoCaption", "IllustrationCaption");

        migrationBuilder.Sql($"""
            DECLARE @Images TABLE (
                PhotoPath nvarchar(255) PRIMARY KEY,
                IllustrationPath nvarchar(255) UNIQUE,
                PhotoCaption nvarchar(250),
                IllustrationCaption nvarchar(250)
            );

            INSERT INTO @Images VALUES
            (N'/images/festivals/chol-chnam-thmay-1.jpg', N'/images/illustrations/chol-chnam-thmay-1.webp', N'Lên chùa làm lễ rước Đại lịch trong Tết Chol Chnam Thmay tại Campuchia.', N'Chi tiết tranh minh họa Tết Chol Chnam Thmay.'),
            (N'/images/festivals/chol-chnam-thmay-2.jpg', N'/images/illustrations/chol-chnam-thmay-2.webp', N'Người dân cầu nguyện tại chùa trong dịp Tết Khmer ở Campuchia.', N'Tranh minh họa Tết Chol Chnam Thmay.'),
            (N'/images/festivals/sen-dolta-1.jpg', N'/images/illustrations/sen-dolta-1.webp', N'Đồng bào Khmer thực hiện nghi lễ trong dịp Sen Dolta.', N'Chi tiết tranh minh họa lễ Sen Dolta.'),
            (N'/images/festivals/sen-dolta-2.jpg', N'/images/illustrations/sen-dolta-2.webp', N'Cúng dường chư tăng trong lễ Sen Dolta của người Khmer Nam Bộ.', N'Tranh minh họa lễ Sen Dolta.'),
            (N'/images/festivals/ok-om-bok-1.jpg', N'/images/illustrations/ok-om-bok-1.webp', N'Tái hiện nghi thức cúng trăng Ok Om Bok tại Làng Văn hóa – Du lịch các dân tộc Việt Nam.', N'Tranh minh họa lễ Ok Om Bok.'),
            (N'/images/festivals/ok-om-bok-2.jpg', N'/images/illustrations/ok-om-bok-2.webp', N'Nghi thức đút cốm dẹp trong hoạt động tái hiện lễ Ok Om Bok.', N'Chi tiết tranh minh họa lễ Ok Om Bok.'),
            (N'/images/festivals/dua-ghe-ngo-1.jpg', N'/images/illustrations/dua-ghe-ngo-1.webp', N'Đua ghe ngo tại Phước Long năm 2025 – góc ảnh 1.', N'Chi tiết tranh minh họa đua ghe ngo.'),
            (N'/images/festivals/dua-ghe-ngo-2.jpg', N'/images/illustrations/dua-ghe-ngo-2.webp', N'Đua ghe ngo tại Phước Long năm 2025 – góc ảnh 2.', N'Tranh minh họa đua ghe ngo.'),
            (N'/images/festivals/kathina-1.jpg', N'/images/illustrations/kathina-1.webp', N'Nghi lễ dâng y Kathina tại Làng Văn hóa – Du lịch các dân tộc Việt Nam.', N'Chi tiết tranh minh họa lễ dâng y Kathina.'),
            (N'/images/festivals/kathina-2.jpg', N'/images/illustrations/kathina-2.webp', N'Chư tăng thực hiện nghi thức thọ y Kathina.', N'Tranh minh họa lễ dâng y Kathina.'),
            (N'/images/festivals/phat-dan-1.jpg', N'/images/illustrations/phat-dan-1.webp', N'Đại lễ Phật đản (Visak Bochea) tại Campuchia.', N'Tranh minh họa lễ Phật đản.'),
            (N'/images/festivals/phat-dan-2.jpg', N'/images/illustrations/phat-dan-2.webp', N'Quang cảnh lễ Phật đản (Visak Bochea) tại Campuchia.', N'Chi tiết tranh minh họa lễ Phật đản.'),
            (N'/images/festivals/meak-bochea-1.jpg', N'/images/illustrations/meak-bochea-1.webp', N'Lễ Meak Bochea tại Oudong, tỉnh Kandal, Campuchia, ngày 02/02/2026.', N'Tranh minh họa lễ Meak Bochea.'),
            (N'/images/festivals/meak-bochea-2.jpg', N'/images/illustrations/meak-bochea-2.webp', N'Lễ Meak Bochea tại Oudong, tỉnh Kandal, Campuchia, ngày 02/02/2026.', N'Chi tiết tranh minh họa lễ Meak Bochea.');

            UPDATE festival
            SET AnhDaiDien = images.{nextPath}
            FROM LeHoi festival
            INNER JOIN @Images images ON festival.AnhDaiDien = images.{previousPath};

            UPDATE photo
            SET DuongDan = images.{nextPath},
                ChuThich = CASE WHEN photo.ChuThich = images.{previousCaption}
                                THEN images.{nextCaption} ELSE photo.ChuThich END
            FROM HinhAnhLeHoi photo
            INNER JOIN @Images images ON photo.DuongDan = images.{previousPath};
            """);
    }
}
