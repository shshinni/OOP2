using Microsoft.EntityFrameworkCore;
using OOP2.Models;

namespace OOP2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Таблица Person
            modelBuilder.Entity<Person>(entity =>
            {
                entity.ToTable("Persons");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).ValueGeneratedOnAdd();

                entity.Property(p => p.Surname).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Lastname).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Year).IsRequired();
            });

            // Таблица Student — наследует Person
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Students");
                entity.Property(s => s.Grade).HasDefaultValue(3);
                entity.Property(s => s.Course).HasDefaultValue(1);
                entity.Property(s => s.Studno).HasDefaultValue(0);
            });

            // Таблица Teacher — наследует Person
            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.ToTable("Teachers");
                entity.Property(t => t.Experience).HasDefaultValue(0);
                entity.Property(t => t.Status).HasDefaultValue("assistant").HasMaxLength(50);
            });
        }
    }
}