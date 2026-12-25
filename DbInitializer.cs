using Microsoft.EntityFrameworkCore;
using _89244020158_DuongThiKimOanh.Models;

namespace _89244020158_DuongThiKimOanh.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        var defaultGenres = new[]
        {
            "Shonen – Hành Động",
            "Giả Tưởng – Phép Thuật",
            "Lãng Mạn – Học Đường",
            "Đời Thường – Chữa Lành"
        };

        foreach (var genreName in defaultGenres)
        {
            if (!await context.Genres.AnyAsync(g => g.Name == genreName))
            {
                context.Genres.Add(new Genre { Name = genreName });
            }
        }
        await context.SaveChangesAsync();

        var genres = await context.Genres.ToListAsync();
        Genre FindGenre(string name) => genres.First(g => g.Name == name);

        var shonen = FindGenre("Shonen – Hành Động");
        var fantasy = FindGenre("Giả Tưởng – Phép Thuật");
        var romance = FindGenre("Lãng Mạn – Học Đường");
        var healing = FindGenre("Đời Thường – Chữa Lành");

        var defaultMovies = new List<Movie>
        {
            new()
            {
                Title = "Kiếm Sĩ Ánh Trăng: Lời Thề Hoa Anh Đào",
                Summary = "Ấn bản Blu-ray Collector kèm Artbook 48 trang. Theo chân kiếm sĩ trẻ bảo vệ ngôi đền cổ dưới đêm trăng tròn giữa cơn mưa hoa anh đào rực rỡ.",
                ReleaseDate = new DateTime(2027, 4, 18),
                Genre = shonen.ID.ToString(),
                GenreID = shonen.ID,
                Price = 195000m,
                Rated = 4.9,
                PicturePath = "/images/anime-kiem-si-anh-trang.jpg"
            },
            new()
            {
                Title = "Chuyến Tàu Xuyên Dải Ngân Hà",
                Summary = "Phiên bản giới hạn hộp thiếc kèm 3 postcard minh họa. Hành trình kỳ diệu trên chuyến tàu hơi nước bay qua những vì sao và ký ức tuổi thơ.",
                ReleaseDate = new DateTime(2027, 6, 12),
                Genre = fantasy.ID.ToString(),
                GenreID = fantasy.ID,
                Price = 175000m,
                Rated = 4.8,
                PicturePath = "/images/anime-chuyen-tau-ngan-ha.jpg"
            },
            new()
            {
                Title = "Học Viện Phép Thuật Gió Mùa",
                Summary = "Bản Full HD phụ đề Việt – Nhật – Anh cùng đĩa nhạc nền OST. Câu chuyện về nữ pháp sư tập sự khám phá bí mật hòn đảo nổi trên mây.",
                ReleaseDate = new DateTime(2027, 7, 25),
                Genre = fantasy.ID.ToString(),
                GenreID = fantasy.ID,
                Price = 165000m,
                Rated = 4.7,
                PicturePath = "/images/anime-phep-thuat-gio-mua.jpg"
            },
            new()
            {
                Title = "Mùa Hè Có Tiếng Ve Ngân",
                Summary = "Ấn bản đặc biệt mùa hè với màu sắc điện ảnh trong trẻo, kể về cuộc gặp gỡ định mệnh nơi ga tàu ven biển và lời hứa năm 17 tuổi.",
                ReleaseDate = new DateTime(2027, 8, 14),
                Genre = romance.ID.ToString(),
                GenreID = romance.ID,
                Price = 145000m,
                Rated = 4.9,
                PicturePath = "/images/anime-mua-he-co-tieng-ve.jpg"
            },
            new()
            {
                Title = "Thư Viện Ký Ức Trong Mưa",
                Summary = "Bản Blu-ray sắc nét tặng kèm bookmark hoa cẩm tú cầu. Nơi những trang sách cũ lưu giữ những bức thư chưa kịp gửi suốt bốn mùa mưa nắng.",
                ReleaseDate = new DateTime(2027, 9, 20),
                Genre = romance.ID.ToString(),
                GenreID = romance.ID,
                Price = 135000m,
                Rated = 4.8,
                PicturePath = "/images/anime-thu-vien-ky-uc.jpg"
            },
            new()
            {
                Title = "Tiệm Bánh Mèo Mây Bên Đồi",
                Summary = "Tác phẩm hoạt hình chữa lành nhẹ nhàng dành cho mọi lứa tuổi, xoay quanh tiệm bánh nhỏ thơm mùi bơ sữa và chú mèo tam thể đáng yêu bên bờ biển.",
                ReleaseDate = new DateTime(2027, 10, 30),
                Genre = healing.ID.ToString(),
                GenreID = healing.ID,
                Price = 125000m,
                Rated = 5.0,
                PicturePath = "/images/anime-tiem-banh-meo-may.jpg"
            }
        };

        foreach (var movie in defaultMovies)
        {
            if (!await context.Movies.AnyAsync(m => m.Title == movie.Title))
            {
                context.Movies.Add(movie);
            }
        }

        // Xác nhận sẵn các tài khoản chưa được confirm để đăng nhập & Quên mật khẩu hoạt động ngay
        var unconfirmedUsers = await context.Users.Where(u => !u.EmailConfirmed).ToListAsync();
        foreach (var user in unconfirmedUsers)
        {
            user.EmailConfirmed = true;
        }

        await context.SaveChangesAsync();
    }
}
