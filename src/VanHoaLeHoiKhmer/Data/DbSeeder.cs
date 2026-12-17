using VanHoaLeHoiKhmer.Models;
using VanHoaLeHoiKhmer.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace VanHoaLeHoiKhmer.Data;
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, bool development)
    {
        var db = services.GetRequiredService<AppDbContext>();
        if (!await db.VaiTro.AnyAsync())
        {
            db.VaiTro.AddRange(new VaiTro { TenVaiTro = "Admin" }, new VaiTro { TenVaiTro = "NguoiDung" });
            await db.SaveChangesAsync();
        }
        if (!await db.NguoiDung.AnyAsync(x => x.VaiTro.TenVaiTro == "Admin"))
        {
            var config = services.GetRequiredService<IConfiguration>();
            var password = config["Seed:AdminPassword"] ?? (development ? "Khmer@2026" : null);
            if (string.IsNullOrWhiteSpace(password)) throw new InvalidOperationException("Cấu hình Seed:AdminPassword trước khi khởi tạo admin.");
            var hasher = services.GetRequiredService<IPasswordHasher<NguoiDung>>();
            var user = new NguoiDung { HoTen = "Quản trị viên", Email = config["Seed:AdminEmail"] ?? "adminkhmer@gmail.com",
                MaVaiTro = await db.VaiTro.Where(x => x.TenVaiTro == "Admin").Select(x => x.MaVaiTro).SingleAsync() };
            user.MatKhauHash = hasher.HashPassword(user, password);
            db.Add(user); await db.SaveChangesAsync();
        }
        if (await db.LoaiLeHoi.AnyAsync() || await db.LeHoi.AnyAsync()) return;
        var types = new[] {
            new LoaiLeHoi { TenLoai = "Lễ hội truyền thống", MoTa = "Phong tục và nét đẹp văn hóa được gìn giữ qua nhiều thế hệ." },
            new LoaiLeHoi { TenLoai = "Lễ hội Phật giáo", MoTa = "Các ngày lễ gắn với Phật giáo Nam tông Khmer." },
            new LoaiLeHoi { TenLoai = "Lễ hội nông nghiệp – tín ngưỡng", MoTa = "Lòng biết ơn tổ tiên, thiên nhiên và ước vọng mùa màng." }
        };
        db.AddRange(types); await db.SaveChangesAsync();
        var data = new[] {
            ("Chol Chnam Thmay – Tết cổ truyền", "chol-chnam-thmay", 0, "13–16/4 dương lịch (tham khảo)", "Đón năm mới với nghi thức tại chùa, lời chúc an lành và những cuộc sum họp gia đình."),
            ("Sen Dolta – Lễ cúng ông bà", "sen-dolta", 2, "29/8 – 1/9 âm lịch (tham khảo)", "Dịp tưởng nhớ ông bà, tổ tiên và bày tỏ lòng hiếu kính trong cộng đồng Khmer."),
            ("Ok Om Bok – Lễ cúng trăng", "ok-om-bok", 2, "15/10 âm lịch (tham khảo)", "Lễ tạ ơn mặt trăng, cầu mong mùa màng thuận lợi và cuộc sống ấm no."),
            ("Đua ghe ngo", "dua-ghe-ngo", 2, "Gắn với lễ Ok Om Bok (tham khảo)", "Không khí sôi nổi trên sông nước, nơi sức mạnh và tinh thần đoàn kết cùng tỏa sáng."),
            ("Kathina – Lễ dâng y", "kathina", 1, "Sau mùa an cư, tháng 9–11 âm lịch (tham khảo)", "Phật tử dâng y và vật phẩm đến chư tăng, vun bồi lòng thành kính và sẻ chia."),
            ("Phật đản – Visak Bochea", "phat-dan", 1, "15/4 âm lịch (tham khảo)", "Ngày lễ thiêng liêng hướng về những giá trị từ bi, trí tuệ và đời sống an lành."),
            ("Meak Bochea – Magha Puja", "meak-bochea", 1, "Rằm tháng 3 âm lịch (tham khảo)", "Cộng đồng đến chùa lễ Phật, nghe thuyết pháp và thực hành những điều thiện lành.")
        };
        foreach (var (title, slug, type, time, summary) in data)
        {
            var images = FestivalImageCatalog.ForSlug(slug);
            var festival = new LeHoi { TieuDe = title, Slug = slug, MaLoai = types[type].MaLoai, MoTaNgan = summary,
                ThoiGianToChuc = time, DiaDiem = "Các tỉnh Nam Bộ có cộng đồng Khmer sinh sống",
                NoiDung = summary + "\n\nLễ hội là dịp cộng đồng gặp gỡ, cùng thực hành các nghi thức truyền thống và trao truyền văn hóa cho thế hệ trẻ. Tùy địa phương, chương trình và cách tổ chức có thể khác nhau.\n\nThông tin và ngày tổ chức trên website hiện là dữ liệu mẫu. Vui lòng đối chiếu thông báo của địa phương khi lên kế hoạch tham dự.",
                YNghia = "Gìn giữ bản sắc văn hóa Khmer, vun đắp tình cảm gia đình và gắn kết cộng đồng.",
                AnhDaiDien = images.CoverPath, NoiBat = type != 1 };
            foreach (var photo in images.Photos)
                festival.HinhAnhs.Add(new HinhAnhLeHoi { DuongDan = photo.Path, ChuThich = photo.Caption });
            db.Add(festival);
        }
        await db.SaveChangesAsync();
    }
}
