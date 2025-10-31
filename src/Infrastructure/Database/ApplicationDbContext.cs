using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }        
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Tag> Tags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);        

        // Configure User
        var user = modelBuilder.Entity<User>();
        user.HasKey(u => u.Id);        
        user.HasIndex(u => u.Email).IsUnique();
        user.HasIndex(u => u.Username).IsUnique();
        user.Property(u => u.Username).HasMaxLength(100).IsRequired();
        user.Property(u => u.Email).HasMaxLength(100).IsRequired();
        user.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
        user.Property(u => u.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        // Configure UserProfile
        var profile = modelBuilder.Entity<UserProfile>();
        profile.HasKey(p => p.Id);
        profile.Property(p => p.Id).ValueGeneratedOnAdd();
        profile.Property(p => p.FirstName).HasMaxLength(100);
        profile.Property(p => p.LastName).HasMaxLength(100);
        profile.Property(p => p.Bio).HasMaxLength(255);
        profile.Property(p => p.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        profile.HasOne(p => p.User)
               .WithOne(u => u.Profile)
               .HasForeignKey<UserProfile>(p => p.UserId);

        // Configure Post
        var post = modelBuilder.Entity<Post>();
        post.HasKey(p => p.Id);
        post.Property(p => p.Id).ValueGeneratedOnAdd();
        post.Property(p => p.Title).HasMaxLength(100).IsRequired();
        post.Property(p => p.Content).HasMaxLength(255).IsRequired();
        post.Property(p => p.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        post.HasOne(p => p.Author)
            .WithMany(u => u.Posts)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Tag
        var tag = modelBuilder.Entity<Tag>();
        tag.HasKey(t => t.Id);
        tag.Property(t => t.Id).ValueGeneratedOnAdd();
        tag.Property(t => t.Name).HasMaxLength(255).IsRequired();
        
        // Many-to-many Post <-> Tag
        post.HasMany(p => p.Tags)
        .WithMany(t => t.Posts)
        .UsingEntity<Dictionary<string, object>>(
            "PostTags",
            j => j.HasOne<Tag>().WithMany().HasForeignKey("TagId"),
            j => j.HasOne<Post>().WithMany().HasForeignKey("PostId"),
            j =>
            {
                j.HasKey("PostId", "TagId");
            });
    }
}
