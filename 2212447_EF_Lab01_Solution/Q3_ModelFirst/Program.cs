using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Q3_ModelFirst
{
    // "Model First" simulated via EF Core model + migration/EnsureCreated.
    // Model: Blog (1) - (n) Post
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

    public class BloggingContext : DbContext
    {
        public DbSet<Blog> Blogs => Set<Blog>();
        public DbSet<Post> Posts => Set<Post>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Conn.Get("EF_Lab_Q3"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Blog>(e =>
            {
                e.ToTable("Blog");
                e.HasKey(x => x.BlogId);
                e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Post>(e =>
            {
                e.ToTable("Post");
                e.HasKey(x => x.PostId);
                e.Property(x => x.Title).IsRequired().HasMaxLength(200);
                e.Property(x => x.Content).IsRequired();
                e.HasOne(x => x.Blog)
                    .WithMany(b => b.Posts)
                    .HasForeignKey(x => x.BlogId);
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
            using var db = new BloggingContext();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            Console.WriteLine("Q3: Database created from the conceptual model (simulated Model-First).");

            var blog = new Blog { Name = "Xã hội" };
            blog.Posts.Add(new Post { Title = "Bài viết 1", Content = "Nội dung 1" });
            blog.Posts.Add(new Post { Title = "Bài viết 2", Content = "Nội dung 2" });
            db.Blogs.Add(blog);
            db.SaveChanges();

            var data = db.Blogs.Include(b => b.Posts).ToList();
            Console.WriteLine("Q3: Blogs + Posts:");
            foreach (var b in data)
            {
                Console.WriteLine($"- {b.BlogId}: {b.Name}");
                foreach (var p in b.Posts)
                {
                    Console.WriteLine($"   • {p.PostId}: {p.Title}");
                }
            }

            Console.WriteLine("Q3 done.");
        }
    }
}
