namespace VanHoaLeHoiKhmer.Data;

public sealed record FestivalPhoto(string Path, string Caption);
public sealed record FestivalPhotoSet(string Slug, string CoverPath, IReadOnlyList<FestivalPhoto> Photos);

public static class FestivalImageCatalog
{
    public const string Placeholder = "/images/festival-placeholder.svg";

    private static readonly FestivalPhotoSet[] Illustrations =
    [
        Create("chol-chnam-thmay", "Tết Chol Chnam Thmay", 2),
        Create("sen-dolta", "lễ Sen Dolta", 2),
        Create("ok-om-bok", "lễ Ok Om Bok", 1),
        Create("dua-ghe-ngo", "đua ghe ngo", 2),
        Create("kathina", "lễ dâng y Kathina", 2),
        Create("phat-dan", "lễ Phật đản", 1),
        Create("meak-bochea", "lễ Meak Bochea", 1),
    ];

    public static FestivalPhotoSet ForSlug(string slug) => Illustrations.Single(x => x.Slug == slug);

    private static FestivalPhotoSet Create(string slug, string title, int coverNumber)
    {
        var cover = new FestivalPhoto($"/images/illustrations/{slug}-{coverNumber}.webp", $"Tranh minh họa {title}.");
        var detail = new FestivalPhoto($"/images/illustrations/{slug}-{3 - coverNumber}.webp", $"Chi tiết tranh minh họa {title}.");
        return new FestivalPhotoSet(slug, cover.Path, [cover, detail]);
    }
}
