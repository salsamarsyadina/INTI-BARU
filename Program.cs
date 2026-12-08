using Inti.Constants;
using Inti.Data;
using Inti.Data.Seeders;
using Inti.Models.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database Context: MariaDB 10.4.32 (XAMPP)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "server=localhost;port=3306;database=inti_db;user=root;password=;CharSet=utf8mb4;";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(
        connectionString,
        ServerVersion.Create(new Version(10, 4, 32), ServerType.MariaDb)
    );
});

// Authentication & Cookie Configuration
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/akses-ditolak";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(120);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(Peran.Admin));
    options.AddPolicy("PengawasOrAdmin", policy => policy.RequireRole(Peran.Admin, Peran.Pengawas));
    options.AddPolicy("PenggunaOnly", policy => policy.RequireRole(Peran.Pengguna));
});

// Password Hasher & Application Services
builder.Services.AddScoped<IPasswordHasher<Pengguna>, PasswordHasher<Pengguna>>();
builder.Services.AddScoped<Inti.Services.IFileStorageService, Inti.Services.FileStorageService>();
builder.Services.AddScoped<Inti.Services.IQrService, Inti.Services.QrService>();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();


app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Route mappings
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

// Auto-seed database (with fallback for offline/sandbox test)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = services.GetRequiredService<AppDbContext>();
        await DbSeeder.SeedAsync(db, app.Configuration);
        logger.LogInformation("Database seed verification succeeded.");
    }
    catch (Exception ex)
    {
        logger.LogWarning("Database connection/seeding notice: {Message}. Database scripts are also available in Database/schema.sql and Database/seed.sql.", ex.Message);
    }
}

app.Run();
