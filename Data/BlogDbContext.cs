using BlogMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogMVC.Data;

public class BlogDbContext : IdentityDbContext<ApplicationUser>
{
    // Veritabanı bağlantı ayarlarını alır
    public BlogDbContext(
        DbContextOptions<BlogDbContext> options)
        : base(options)
    {
        
    }

    // BlogPosts tablosu
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();

    // Blog yorumları tablosu
    public DbSet<BlogComment> BlogComments => Set<BlogComment>();

    // İlk örnek yazılar
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Blog yorumları veritabanı yapılandırması
        modelBuilder.Entity<BlogComment>(entity =>
        {
            // Yorum içeriği
            entity.Property(c => c.Content)
                .IsRequired()
                .HasMaxLength(2000);
            
            // Blog yazısı ile ilişki
            entity.HasOne(c => c.BlogPost)
                .WithMany(p => p.Comments)
                .HasForeignKey(c => c.BlogPostId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Kullanıcı ile ilişki
            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Sorguları hızlandırmak için indeksler
            entity.HasIndex(c => c.BlogPostId);
            entity.HasIndex(c => c.UserId);
        });

        modelBuilder.Entity<BlogPost>().HasData(
            new BlogPost
            {
                Id = 1,
                Title = "C# Programlama Dili",
                Summary = "C# dilinin temellerini öğreniyoruz.",
                Content = "C# modern ve nesne yönelimli bir programlama dilidir. Microsoft tarafından geliştirilmiştir. Web ve masaüstü uygulamalarında kullanılabilir.",
                PublishedAt = new DateTime(2026, 11, 22)
            },

            new BlogPost
            {
                Id = 2,
                Title = "ASP.NET Core MVC Nedir?",
                Summary = "MVC mimarisini yakından tanıyalım.",
                Content = "ASP.NET Core MVC, web uygulamaları geliştirmek için kullanılan bir framework yapısıdır. Model, View ve Controller bileşenlerinden oluşur.",
                PublishedAt = new DateTime(2026, 11, 21)
            },

            new BlogPost
            {
                Id = 3,
                Title = "SQL Server'a Giriş",
                Summary = "Veritabanı dünyasına ilk adım.",
                Content = "SQL Server, Microsoft tarafından geliştirilen ilişkisel bir veritabanı yönetim sistemidir. Verileri saklamak, sorgulamak ve yönetmek için kullanılır.",
                PublishedAt = new DateTime(2026, 11, 20)
            }
        );
    }
}