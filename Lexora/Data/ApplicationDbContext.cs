
using Lexora.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Article> Articles => Set<Article>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name)
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(c => c.Slug)
                .HasMaxLength(120)
                .IsRequired();

            entity.HasIndex(c => c.Slug)
                .IsUnique();
        });

        builder.Entity<Article>(entity =>
        {
            entity.Property(a => a.Title)
                .HasMaxLength(160)
                .IsRequired();

            entity.Property(a => a.Slug)
                .HasMaxLength(180)
                .IsRequired();

            entity.Property(a => a.Excerpt)
                .HasMaxLength(350);

            entity.Property(a => a.Content)
                .IsRequired();

            entity.Property(a => a.MetaTitle)
                .HasMaxLength(65);

            entity.Property(a => a.MetaDescription)
                .HasMaxLength(160);

            entity.Property(a => a.FeaturedImageUrl)
                .HasMaxLength(500);

            entity.HasIndex(a => a.Slug)
                .IsUnique();

            entity.HasOne(a => a.Category)
                .WithMany(c => c.Articles)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
