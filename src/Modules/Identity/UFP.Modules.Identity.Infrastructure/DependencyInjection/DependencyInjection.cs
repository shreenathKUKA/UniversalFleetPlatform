using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UFP.Modules.Identity.Application.Interfaces;
using UFP.Modules.Identity.Infrastructure.Authentication;
using UFP.Modules.Identity.Infrastructure.Identity;
using UFP.Modules.Identity.Infrastructure.Persistence;
using UFP.Modules.Identity.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using UFP.Modules.Identity.Infrastructure.Seed;
using src.BuildingBlocks.UFP.Caching.Abstractions;
using System.IdentityModel.Tokens.Jwt;

namespace UFP.Modules.Identity.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {


        // Get the connection string from the configuration-------------------------------------------------------------------
        var connectionString = configuration.GetConnectionString("UfpDatabase")
        ?? throw new InvalidOperationException("Connection String was nor found");







        // Add DbContext with PostgreSQL provider and configure migrations history table---------------------------------------

        services.AddDbContext<UFPIdentityDbContext>(options => options.UseNpgsql(connectionString, npgsql =>
        {
            npgsql.MigrationsHistoryTable(
            "__ef_migrations_history", "identity");
        }));







        // Add Identity services and configure options-------------------------------------------------------------------------
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 12;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);

            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<UFPIdentityDbContext>()
        .AddDefaultTokenProviders();


        // Configure JWT authentication--------------------------------------------------------------------------------------
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        var jwtOptions =
            configuration
                .GetSection(JwtOptions.SectionName)
                .Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                "JWT configuration is missing.");

        services
            .AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,

                        ValidateAudience = true,

                        ValidateLifetime = true,

                        ClockSkew = TimeSpan.Zero,

                        ValidateIssuerSigningKey = true,

                        ValidIssuer =
                            jwtOptions.Issuer,

                        ValidAudience =
                            jwtOptions.Audience,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    jwtOptions.SecretKey))
                    };
            
            
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var tokenRevocationService = context.HttpContext.RequestServices.GetRequiredService<ITokenRevocationService>();
                    
                    var jti = context.Principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                    if(string.IsNullOrEmpty(jti))
                    {
                        context.Fail("Token does not contain a jti claim.");
                        return;
                    }

                    if(await tokenRevocationService.IsTokenRevokedAsync(jti))
                    {
                        context.Fail("Token has been revoked.");
                    }
                }
            };
            });

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IGenerateRefreshToken, GenerateRefreshToken>();







        services.AddScoped<IdentitySeeder>();
        // Add services for accessing the current user and identity operations--------------------------------------------------
        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddScoped<IIdentityService, IdentityService>();


        return services;
    }
}