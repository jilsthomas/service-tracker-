using Microsoft.EntityFrameworkCore;
using HelpdeskModule.Models;

namespace HelpdeskModule.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ServiceTracker> ServiceTrackers { get; set; }
        public DbSet<EmployeeRegistration> Employees { get; set; }
        public DbSet<EmpMaster> EmpMasters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure ServiceTracker
            modelBuilder.Entity<ServiceTracker>()
                .ToTable("ServiceTrackers")
                .HasKey(t => t.TicketID);

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.EmployeeID)
                .IsRequired()
                .HasMaxLength(6);

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.EMP_NAME)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.PHONE)
                .IsRequired()
                .HasMaxLength(15);

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.ProblemType)
                .IsRequired()
                .HasConversion(
                    v => v.ToString(),
                    v => (ProblemType)Enum.Parse(typeof(ProblemType), v)
                );

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.SubCategory)
                .IsRequired()
                .HasConversion(
                    v => v.ToString(),
                    v => (SubCategory)Enum.Parse(typeof(SubCategory), v)
                );

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.Hold)
                .HasDefaultValue('N');

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.Resolved)
                .HasDefaultValue('N');

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.SubmissionDate)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<ServiceTracker>()
                .Property(t => t.FileName)
                .HasMaxLength(255);

            // Configure EmpMaster
            modelBuilder.Entity<EmpMaster>()
                .ToTable("emp_master")
                .HasKey(e => e.EMP_CODE);

            // Configure EmployeeRegistration
            modelBuilder.Entity<EmployeeRegistration>()
                .ToTable("Employees_registration")
                .HasKey(e => e.EmployeeID);
        }
    }
}