using UFP.Modules.Identity.Infrastructure.DependencyInjection;
using UFP.Modules.Identity.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// UFP modules
builder.Services.AddIdentityModule(builder.Configuration);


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

// Health endpoint
app.MapGet("/health", () =>
    Results.Ok(new
    {
        Application = "Universal Fleet Platform",
        Status = "Healthy"
    }))
    .WithName("HealthCheck");

app.Run();