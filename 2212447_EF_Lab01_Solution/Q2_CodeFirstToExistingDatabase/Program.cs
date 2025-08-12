using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Q2_CodeFirstToExistingDatabase
{
    public partial class Blog
    {
        public int BlogId { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
    }

    public partial class Post
    {
        public int PostId { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public int BlogId { get; set; }
        public virtual Blog? Blog { get; set; }
    }

    public partial class Student
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentAddress { get; set; }
    }

    public partial class EfLabQ2Context : DbContext
    {
        public virtual DbSet<Blog> Blogs { get; set; } = null!;
        public virtual DbSet<Post> Posts { get; set; } = null!;
        public virtual DbSet<Student> Students { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Conn.Get("EF_Lab_Q2"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Blog>(entity =>
            {
                entity.ToTable("Blog");
                entity.HasKey(e => e.BlogId);
                entity.Property(e => e.Name).HasMaxLength(100).IsUnicode(true);
            });

            modelBuilder.Entity<Post>(entity =>
            {
                entity.ToTable("Post");
                entity.HasKey(e => e.PostId);
                entity.Property(e => e.Title).HasMaxLength(200).IsUnicode(true);
                entity.Property(e => e.Content).IsUnicode(true);

                entity.HasOne(d => d.Blog)
                    .WithMany(p => p.Posts)
                    .HasForeignKey(d => d.BlogId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Post_Blog");
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Student");
                entity.HasKey(e => e.StudentId);
                entity.Property(e => e.StudentName).HasMaxLength(50).IsUnicode(true);
                entity.Property(e => e.StudentAddress).HasMaxLength(50).IsUnicode(true);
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
            return $"Server=(localdb)\\MSSQLLocalDB;Database={defaultDbName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Q2: Expecting database already exists (run Scripts/CreateQ2Database.sql first).");

            using var db = new EfLabQ2Context();

            var xaHoiPosts = db.Posts.Include(p => p.Blog)
                .Where(p => p.Blog!.Name == "Xã hội")
                .Select(p => new { p.PostId, p.Title, Blog = p.Blog!.Name })
                .ToList();

            Console.WriteLine("\nQ2: Các Post thuộc Blog 'Xã hội':");
            foreach (var p in xaHoiPosts)
            {
                Console.WriteLine($"  PostId={p.PostId} | Title={p.Title} | Blog={p.Blog}");
            }

            // Try to read Students if table exists
            try
            {
                var count = db.Students.Count();
                Console.WriteLine($"\nQ2: Bảng Student tồn tại, hiện có {count} dòng.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nQ2: Chưa có bảng Student. Hãy chạy Scripts/AddStudent.sql rồi (tùy chọn) chạy lại scaffold.");
            }

            Console.WriteLine("\nQ2 done.");
        }
    }
}
