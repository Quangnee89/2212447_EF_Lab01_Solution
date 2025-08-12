using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Q4_DatabaseFirst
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

    public partial class EfLabQ4Context : DbContext
    {
        public virtual DbSet<Blog> Blogs { get; set; } = null!;
        public virtual DbSet<Post> Posts { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Conn.Get("EF_Lab_Q4"));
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
            Console.WriteLine("Q4: Expecting database already exists (run Scripts/CreateQ4Database.sql first).");

            using var db = new EfLabQ4Context();
            var blogs = db.Blogs.Include(b => b.Posts).ToList();

            Console.WriteLine("\nQ4: Blogs + Posts:");
            foreach (var b in blogs)
            {
                Console.WriteLine($"- Blog {b.BlogId}: {b.Name}");
                foreach (var p in b.Posts)
                {
                    Console.WriteLine($"   • Post {p.PostId}: {p.Title}");
                }
            }

            Console.WriteLine("\nQ4 done.");
        }
    }
}
