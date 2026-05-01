using Ecommerce.API.Endpoints;
using Ecommerce.API.Middleware;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Extensions;
using Ecommerce.Infrastructure;
using Ecommerce.Infrastructure.Extensions;
using Ecommerce.Infrastructure.Persistence;
using Ecommerce.Infrastructure.Persistence.Seed;
using Ecommerce.WebApi.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------
// 1. JWT Configuration & Authentication
// -----------------------------------------------------------
// We extract JWT settings from appsettings.json
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing in configuration.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT Issuer is missing in configuration.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT Audience is missing in configuration.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            RoleClaimType = ClaimTypes.Role, // Important for [Authorize(Roles = "Admin")]
            NameClaimType = ClaimTypes.Name
        };
    });

// -----------------------------------------------------------
// 2. Authorization Policies
// -----------------------------------------------------------
builder.Services.AddAuthorization(options =>
{
    // Policy-based authorization is more flexible than simple Roles
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});

// -----------------------------------------------------------
// 3. Register Layer-Specific Services (Clean Architecture)
// -----------------------------------------------------------
// Registers MediatR, FluentValidation, and AutoMapper from Application layer
builder.Services.AddApplicationServices();

// Registers DbContext and Repositories from Infrastructure layer
builder.Services.AddInfrastructureServices(builder.Configuration);

// -----------------------------------------------------------
// 4. API & Standard Services
// -----------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Optional: You can add Swagger Security Definition here for JWT testing
});


builder.Services.AddScoped<ITokenService, TokenService>();


// --- Build the WebApplication ---
var app = builder.Build();

// -----------------------------------------------------------
// 5. Database Automation (Migration & Seeding)
// -----------------------------------------------------------
// This block runs every time the app starts to ensure DB is up to date
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        // Apply pending migrations automatically
        await context.Database.MigrateAsync();
        // Seed default data (like Admin user)
        await DbInitializer.SeedAdminUser(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during database migration or seeding.");
    }
}

// -----------------------------------------------------------
// 6. Middleware Pipeline (Order is critical here)
// -----------------------------------------------------------

// Global Exception Handler should be the first middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Auth middlewares must come before Routing/Endpoints
app.UseAuthentication();
app.UseAuthorization();

// -----------------------------------------------------------
// 7. Endpoint Mappings (Minimal APIs & Controllers)
// -----------------------------------------------------------
app.MapControllers();

// Grouping endpoints for better organization and applying security
app.MapGroup("/api/products")
   .WithTags("Products")
   .MapProductsEndpoints()
   .RequireAuthorization("AdminPolicy"); // Restricted to Admins

app.MapGroup("/api/categories")
   .WithTags("Categories")
   .MapCategoriesEndpoints()
   .RequireAuthorization("AdminPolicy");

// User and Cart endpoints
app.MapUserEndpoints();
app.MapCartEndpoints();
app.MapOrderEndpoints();


app.Run();
