using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using SFA.DAS.HmrcMock.Infrastructure.Sql.Entities;

namespace SFA.DAS.HmrcMock.Infrastructure.Sql;

[ExcludeFromCodeCoverage]
public class HmrcMockDbContext(DbContextOptions<HmrcMockDbContext> options) : DbContext(options)
{
    public DbSet<GatewayUserEntity> GatewayUsers => Set<GatewayUserEntity>();
    public DbSet<ApplicationEntity> Applications => Set<ApplicationEntity>();
    public DbSet<ScopeEntity> Scopes => Set<ScopeEntity>();
    public DbSet<EmpRefEntity> EmpRefs => Set<EmpRefEntity>();
    public DbSet<DeclarationEntity> Declarations => Set<DeclarationEntity>();
    public DbSet<FractionEntity> Fractions => Set<FractionEntity>();
    public DbSet<FractionCalculationDateEntity> FractionCalculationDates => Set<FractionCalculationDateEntity>();
    public DbSet<AuthRequestEntity> AuthRequests => Set<AuthRequestEntity>();
    public DbSet<AuthCodeEntity> AuthCodes => Set<AuthCodeEntity>();
    public DbSet<AuthRecordEntity> AuthRecords => Set<AuthRecordEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GatewayUserEntity>(e =>
        {
            e.ToTable("GatewayUsers");
            e.HasKey(x => x.GatewayId);
            e.Property(x => x.GatewayId).HasMaxLength(200);
            e.Property(x => x.Password).HasMaxLength(200);
            e.Property(x => x.EmpRef).HasMaxLength(50);
            e.Property(x => x.Name).HasMaxLength(200);
            e.HasIndex(x => x.EmpRef);
        });

        modelBuilder.Entity<ApplicationEntity>(e =>
        {
            e.ToTable("Applications");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.ClientId).IsUnique();
            e.Property(x => x.ClientId).HasMaxLength(200);
        });

        modelBuilder.Entity<ScopeEntity>(e =>
        {
            e.ToTable("Scopes");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<EmpRefEntity>(e =>
        {
            e.ToTable("EmpRefs");
            e.HasKey(x => x.EmpRef);
            e.Property(x => x.EmpRef).HasMaxLength(50);
        });

        modelBuilder.Entity<DeclarationEntity>(e =>
        {
            e.ToTable("Declarations");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.EmpRef);
            e.Property(x => x.EmpRef).HasMaxLength(50);
            e.Property(x => x.PayrollYear).HasMaxLength(10);
        });

        modelBuilder.Entity<FractionEntity>(e =>
        {
            e.ToTable("Fractions");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.EmpRef);
            e.Property(x => x.EmpRef).HasMaxLength(50);
        });

        modelBuilder.Entity<FractionCalculationDateEntity>(e =>
        {
            e.ToTable("FractionCalculationDate");
            e.HasKey(x => x.Id);
        });

        modelBuilder.Entity<AuthRequestEntity>(e =>
        {
            e.ToTable("AuthRequests");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(24).IsFixedLength();
        });

        modelBuilder.Entity<AuthCodeEntity>(e =>
        {
            e.ToTable("AuthCodes");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.AuthorizationCode).IsUnique();
        });

        modelBuilder.Entity<AuthRecordEntity>(e =>
        {
            e.ToTable("AuthRecords");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(24).IsFixedLength();
            e.HasIndex(x => x.AccessToken).IsUnique();
            e.HasIndex(x => x.RefreshToken).IsUnique();
        });
    }
}
