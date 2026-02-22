using InnoclinicOffices.Application.Interfaces;
using InnoclinicOffices.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicOffices.Persistence.Context
{
    public class ApiDbContext : DbContext, IApiDbContext
    {
        public ApiDbContext() : base() { }
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql();
        }

        public DbSet<Office> Offices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(60);

                entity.Property(x => x.Address)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(x => x.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(31);

                entity.Property(x => x.Status)
                    .HasDefaultValue(true);

                entity.Property(e => e.CreateDateTime)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
