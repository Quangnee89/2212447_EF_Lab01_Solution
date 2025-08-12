using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Q1_CodeFirstToNewDatabase
{
    // Models
    public class Blog
    {
        public int BlogId { get; set; }
        public string Name { get; set; } = null!;
        public List<Post> Posts { get; set; } = new();
    }

    public class Post
    {
        public int PostId { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int BlogId { get; set; }
        public Blog? Blog { get; set; }
    }

    // DbContext
    public class BloggingContext : DbContext
    {
        public DbSet<Blog> Blogs => Set<Blog>();
        public DbSet<Post> Posts => Set<Post>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Conn.Get("EF_Lab_Q1"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Blog>(e =>
            {
                e.HasKey(b => b.BlogId);
                e.Property(b => b.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Post>(e =>
            {
                e.HasKey(p => p.PostId);
                e.Property(p => p.Title).IsRequired().HasMaxLength(200);
                e.Property(p => p.Content).IsRequired();
                e.HasOne(p => p.Blog)
                    .WithMany(b => b.Posts)
                    .HasForeignKey(p => p.BlogId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }

    internal static class Conn
    {
        public static string Get(string defaultDbName)
        {
            var env = Environment.GetEnvironmentVariable("EF_LAB_CS");
            if (!string.IsNullOrWhiteSpace(env))
            {
                return env.Replace("{DB}", defaultDbName);
            }
            // Default to LocalDB
            return $"Server=(localdb)\\MSSQLLocalDB;Database={defaultDbName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            using var db = new BloggingContext();

            // (a) Generate database from model (Code First)
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            Console.WriteLine("Q1: Database created.");

            // (b) Seed Blog table
            var blogs = new[]
            {
                new Blog { Name = "Văn hóa" },
                new Blog { Name = "Xã hội" },
                new Blog { Name = "Tự nhiên" },
                new Blog { Name = "Kinh tế" },
            };
            db.Blogs.AddRange(blogs);
            db.SaveChanges();
            Console.WriteLine("Q1: Seeded Blogs.");

            // (c) Seed Post table
            var posts = new[]
            {
                new Post { Title = "Bóng đá Việt Nam thay huấn luyện viên", Content = "Ông Nguyễn Hữu Thắng trở thành tân huấn luyện viên tuyển Việt Nam", BlogId = blogs[0].BlogId },
                new Post { Title = "Tiêm phòng vắc xin bệnh dại", Content = "Tiêm phòng ngày 25/02/2012", BlogId = blogs[1].BlogId },
                new Post { Title = "Tin tự nhiên", Content = "Tin tự nhiên", BlogId = blogs[1].BlogId },
                new Post { Title = "ABC", Content = "DEF", BlogId = blogs[3].BlogId },
            };
            db.Posts.AddRange(posts);
            db.SaveChanges();
            Console.WriteLine("Q1: Seeded Posts.");

            // (d) Query Posts where Blog.Name == "Xã hội"
            var xaHoiPosts = db.Posts
                .Include(p => p.Blog)
                .Where(p => p.Blog!.Name == "Xã hội")
                .Select(p => new { p.PostId, p.Title, Blog = p.Blog!.Name })
                .ToList();

            Console.WriteLine("\nQ1(d): Các Post thuộc Blog 'Xã hội':");
            foreach (var p in xaHoiPosts)
            {
                Console.WriteLine($"  PostId={p.PostId} | Title={p.Title} | Blog={p.Blog}");
            }

            // (e) Delete Post with PostId = 4 using Attach + Remove style
            var stubDelete = new Post { PostId = 4 };
            db.Attach(stubDelete);
            db.Remove(stubDelete);
            db.SaveChanges();
            Console.WriteLine("\nQ1(e): Đã xóa PostId=4.");

            // (f) Update Title for PostId = 3 using Attach + Modified
            var stubUpdate = new Post { PostId = 3, Title = "Tin không tự nhiên", Content = "Tin tự nhiên", BlogId = blogs[1].BlogId };
            db.Attach(stubUpdate);
            db.Entry(stubUpdate).Property(p => p.Title).IsModified = true;
            db.SaveChanges();
            Console.WriteLine("Q1(f): Đã cập nhật Title cho PostId=3 -> 'Tin không tự nhiên'.");

            // (g) Query all Blogs with their Posts
            Console.WriteLine("\nQ1(g): Toàn bộ Blog và Posts:");
            var all = db.Blogs.Include(b => b.Posts).ToList();
            foreach (var b in all)
            {
                Console.WriteLine($"- Blog {b.BlogId}: {b.Name}");
                foreach (var p in b.Posts)
                {
                    Console.WriteLine($"    • Post {p.PostId}: {p.Title}");
                }
            }

            Console.WriteLine("\nQ1 done.");
        }
    }
}
