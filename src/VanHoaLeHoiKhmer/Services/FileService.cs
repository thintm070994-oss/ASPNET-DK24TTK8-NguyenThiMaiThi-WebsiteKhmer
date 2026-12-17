namespace VanHoaLeHoiKhmer.Services;

public interface IFileService
{
    Task ValidateAsync(IFormFile file);
    Task<string> LuuAnhAsync(IFormFile file, string thuMuc);
    void Xoa(string? path);
}
public class FileService(IWebHostEnvironment env) : IFileService
{
    public async Task ValidateAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png" }.Contains(ext) || file.Length is <= 0 or > 3 * 1024 * 1024)
            throw new InvalidOperationException("Chỉ nhận ảnh JPG/JPEG, PNG, tối đa 3 MB/ảnh.");
        await using var stream = file.OpenReadStream();
        var bytes = new byte[12];
        var n = await stream.ReadAtLeastAsync(bytes, 12, throwOnEndOfStream: false);
        var valid = n >= 12 && (ext switch
        {
            ".jpg" or ".jpeg" => bytes[0] == 0xff && bytes[1] == 0xd8 && bytes[2] == 0xff,
            ".png" => bytes.AsSpan(0, 8).SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}),
            _ => false
        });
        if (!valid) throw new InvalidOperationException("Nội dung tệp không phải ảnh hợp lệ.");
    }
    public async Task<string> LuuAnhAsync(IFormFile file, string thuMuc)
    {
        await ValidateAsync(file);
        if (thuMuc is not ("lehoi" or "hoso")) throw new InvalidOperationException("Thư mục không hợp lệ.");
        var name = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant();
        var folder = Path.Combine(env.WebRootPath, "uploads", thuMuc);
        Directory.CreateDirectory(folder);
        var fullPath = Path.Combine(folder, name);
        try
        {
            await using var stream = File.Create(fullPath);
            await file.CopyToAsync(stream);
        }
        catch
        {
            if (File.Exists(fullPath)) File.Delete(fullPath);
            throw;
        }
        return $"/uploads/{thuMuc}/{name}";
    }
    public void Xoa(string? path)
    {
        // Chỉ xóa tệp upload do ứng dụng tạo, giữ nguyên ảnh seed dùng chung.
        if (path is null || (!path.StartsWith("/uploads/lehoi/") && !path.StartsWith("/uploads/hoso/"))) return;
        var root = Path.GetFullPath(Path.Combine(env.WebRootPath, "uploads")) + Path.DirectorySeparatorChar;
        var fullPath = Path.GetFullPath(Path.Combine(env.WebRootPath, path.TrimStart('/')));
        if (fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath)) File.Delete(fullPath);
    }
}
