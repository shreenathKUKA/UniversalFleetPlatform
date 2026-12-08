using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UFP.Modules.Identity.Domain.Entities;
using UFP.Modules.Identity.Infrastructure.Identity;

namespace UFP.Modules.Identity.Infrastructure.Persistence;

public sealed class UFPIdentityDbContext
    : IdentityDbContext<
        ApplicationUser,
        ApplicationRole,
        Guid>
{
    public UFPIdentityDbContext(
        DbContextOptions<UFPIdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<RefreshToken>
    RefreshTokens => Set<RefreshToken>();

    public DbSet<AuthenticationAudit>
        AuthenticationAudits => Set<AuthenticationAudit>();

    protected override void OnModelCreating(
        ModelBuilder builder)
    {
        base.OnModelCreating(builder);


        // ...... Here we create Database tables and their relationships, constraints, and indexes for the Identity module--------.
        //  This is where we define how our entities map to the database schema.    



        builder.HasDefaultSchema("identity");

        builder.Entity<ApplicationUser>()
            .ToTable("users");

        builder.Entity<ApplicationRole>()
            .ToTable("roles");

        builder.Entity<IdentityUserRole<Guid>>()
            .ToTable("user_roles");

        builder.Entity<IdentityUserClaim<Guid>>()
            .ToTable("user_claims");

        builder.Entity<IdentityRoleClaim<Guid>>()
            .ToTable("role_claims");

        builder.Entity<IdentityUserToken<Guid>>()
            .ToTable("user_tokens");

        builder.Entity<IdentityUserLogin<Guid>>()
            .ToTable("user_logins");

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.DisplayName)
                .HasMaxLength(200)
                .IsRequired();

            entity.HasIndex(x => x.NormalizedEmail)
                .IsUnique();

            entity.HasIndex(x => x.IsActive);

            entity.HasIndex(x => x.CreatedAtUtc);
        });

        builder.Entity<AuthenticationAudit>(entity =>
        {
            entity.ToTable("authentication_audits");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Email)
                .HasMaxLength(320)
                .IsRequired();

            entity.Property(x => x.Action)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.FailureReason)
                .HasMaxLength(500);

            entity.Property(x => x.IpAddress)
                .HasMaxLength(100);

            entity.HasIndex(x => x.Email);

            entity.HasIndex(x => x.CreatedAtUtc);
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");

            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.Token)
                .IsUnique();


        });
    }
}