using Microsoft.EntityFrameworkCore;
using UygulamaHavuzu.Domain.Entities;

namespace UygulamaHavuzu.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Todo> Todos { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users"); 

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Username).HasColumnName("username");
                entity.Property(e => e.Password).HasColumnName("password");
            });

            modelBuilder.Entity<Todo>(entity =>
            {
                entity.ToTable("todos"); 

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.IsCompleted).HasColumnName("is_completed");
                entity.Property(e => e.UserId).HasColumnName("user_id");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}



