using Microsoft.EntityFrameworkCore;
using MyMvcApp.Models;

namespace MyMvcApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.Property(e => e.DailyRate).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Payroll>(entity =>
            {
                entity.Property(p => p.GrossPay).HasColumnType("decimal(18,2)");
                entity.Property(p => p.Deduction).HasColumnType("decimal(18,2)");
                entity.Property(p => p.NetPay).HasColumnType("decimal(18,2)");
                entity.Property(p => p.DaysWorked).HasColumnType("decimal(18,2)");

                entity.HasOne(p => p.Employee)
                      .WithMany(e => e.Payrolls)
                      .HasForeignKey(p => p.EmployeeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
