using UFP.Modules.Identity.Infrastructure.DependencyInjection;
using UFP.Modules.Identity.Infrastructure.Seed;
using Microsoft.OpenApi;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration;

using UFP.Caching.DependencyInjection;
using UFP.Modules.Identity.Application.Interfaces;
using UFP.Modules.Identity.Contracts.Authentication;
using UFP.API.Endpoints.Identity;
using UFP.Modules.Licensing.Infrastructure.DependencyInjection;


var builder = WebApplication.CreateBuilder(args);


// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});




// Add services to the for redis.

builder.Services.AddCaching(builder.Configuration);
// UFP modules
builder.Services.AddIdentityModule(builder.Configuration);


builder.Services.AddLicensingModule(builder.Configuration);

// Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// 1. Role Seeder

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
    await seeder.SeedAsync();
}

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();




// --- Endpoint Calling Section ---------------------------------------------------------------------------------------
app.MapIdentityEndpoints();

// Health endpoint
app.MapGet("/health", () =>
    Results.Ok(new
    {
        Application = "Universal Fleet Platform",
        Status = "Healthy"
    }))
    .WithName("HealthCheck");

app.Run();