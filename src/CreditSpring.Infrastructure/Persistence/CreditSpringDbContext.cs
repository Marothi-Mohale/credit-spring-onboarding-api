using CreditSpring.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LoanApplication = CreditSpring.Domain.Entities.Application;

namespace CreditSpring.Infrastructure.Persistence;

public class CreditSpringDbContext : DbContext
{
    public CreditSpringDbContext(DbContextOptions<CreditSpringDbContext> options)
        : base(options)
    {
    }

    public DbSet<Applicant> Applicants => Set<Applicant>();
    public DbSet<LoanApplication> Applications => Set<LoanApplication>();
    public DbSet<EmploymentDetail> EmploymentDetails => Set<EmploymentDetail>();
    public DbSet<IncomeExpenseProfile> IncomeExpenseProfiles => Set<IncomeExpenseProfile>();
    public DbSet<LoanOffer> LoanOffers => Set<LoanOffer>();
    public DbSet<ApplicationStatusHistory> ApplicationStatusHistories => Set<ApplicationStatusHistory>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Applicant>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(100).IsRequired();
            entity.Property(x => x.IdNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(30).IsRequired();

            entity.Property(x => x.MaritalStatus).HasMaxLength(50);
            entity.Property(x => x.ResidentialAddressLine1).HasMaxLength(200);
            entity.Property(x => x.ResidentialAddressLine2).HasMaxLength(200);
            entity.Property(x => x.City).HasMaxLength(100);
            entity.Property(x => x.Province).HasMaxLength(100);
            entity.Property(x => x.PostalCode).HasMaxLength(20);
        });

        modelBuilder.Entity<LoanApplication>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Applicant)
                .WithMany()
                .HasForeignKey(x => x.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmploymentDetail>(entity =>
        {
            entity.HasKey(x => x.Id);

             entity.Property(x => x.EmployerName).HasMaxLength(200);
             entity.Property(x => x.JobTitle).HasMaxLength(100);
             entity.Property(x => x.EmployerPhoneNumber).HasMaxLength(30)

            entity.HasOne(x => x.Application)
                .WithMany()
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<IncomeExpenseProfile>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Application)
                .WithMany()
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LoanOffer>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Application)
                .WithMany()
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ApplicationStatusHistory>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Application)
                .WithMany()
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditEvent>(entity =>
        {
            entity.HasKey(x => x.Id);
        });
    }
}