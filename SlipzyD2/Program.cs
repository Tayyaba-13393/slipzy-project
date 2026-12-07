//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using SlipzyD2.Data;
//using SlipzyD2.Models;

//var builder = WebApplication.CreateBuilder(args);

//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
//    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(connectionString));

//builder.Services
//    .AddDefaultIdentity<ApplicationUser>(options =>
//    {
//        options.SignIn.RequireConfirmedAccount = false;
//        options.User.RequireUniqueEmail = true;

//        options.Password.RequiredLength = 8;
//        options.Password.RequireDigit = true;
//        options.Password.RequireUppercase = true;
//        options.Password.RequireLowercase = true;
//        options.Password.RequireNonAlphanumeric = true;
//    })
//    .AddEntityFrameworkStores<ApplicationDbContext>();

//builder.Services.ConfigureApplicationCookie(options =>
//{
//    options.LoginPath = "/Account/Login";
//    options.AccessDeniedPath = "/Account/Login";
//});

//builder.Services.AddControllersWithViews();
//builder.Services.AddRazorPages();

//var app = builder.Build();

//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Splash}/{id?}");

//app.MapRazorPages();

//app.Run();

//using System.Data;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.Data.SqlClient;
//using Microsoft.EntityFrameworkCore;
//using SlipzyD2.Data;
//using SlipzyD2.Models;
//using SlipzyD2.Repositories;
//using SlipzyD2.Repositories.Interfaces;
//var builder = WebApplication.CreateBuilder(args);

//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
//    ?? throw new InvalidOperationException(
//        "Connection string 'DefaultConnection' was not found.");

//// Existing Identity database connection (EF Core)
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(connectionString));

//// Dapper database connection
//builder.Services.AddScoped<IDbConnection>(_ =>
//    new SqlConnection(connectionString));
//// Dapper connection factory
//builder.Services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();

//// Repository Dependency Injection
//builder.Services.AddScoped<CategoryRepository>();

//builder.Services.AddScoped<ICategoryRepository>(
//    provider =>
//        provider.GetRequiredService<CategoryRepository>());

//builder.Services.AddScoped<IRepository<Category>>(
//    provider =>
//        provider.GetRequiredService<CategoryRepository>()); builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
//builder.Services.AddScoped<IPurchaseItemRepository, PurchaseItemRepository>();
//builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
//// Existing ASP.NET Core Identity
//builder.Services
//    .AddDefaultIdentity<ApplicationUser>(options =>
//    {
//        options.SignIn.RequireConfirmedAccount = false;
//        options.User.RequireUniqueEmail = true;

//        options.Password.RequiredLength = 8;
//        options.Password.RequireDigit = true;
//        options.Password.RequireUppercase = true;
//        options.Password.RequireLowercase = true;
//        options.Password.RequireNonAlphanumeric = true;
//    })
//    .AddEntityFrameworkStores<ApplicationDbContext>();

//builder.Services.ConfigureApplicationCookie(options =>
//{
//    options.LoginPath = "/Account/Login";
//    options.AccessDeniedPath = "/Account/Login";
//});

//builder.Services.AddControllersWithViews();
//builder.Services.AddRazorPages();
//builder.Services.AddMemoryCache();

//builder.Services.AddSession(options =>
//{
//    options.IdleTimeout = TimeSpan.FromMinutes(30);

//    options.Cookie.HttpOnly = true;

//    options.Cookie.IsEssential = true;
//});
//var app = builder.Build();

//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();
//app.UseSession();
//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Splash}/{id?}");

//app.MapRazorPages();

//app.Run();

using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SlipzyD2.Data;
using SlipzyD2.Models;
using SlipzyD2.Repositories;
using SlipzyD2.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found.");

// Database connection for EF Core Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Dapper database connection
builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(connectionString));

// Dapper connection factory
builder.Services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();

// Repository Dependency Injection
builder.Services.AddScoped<CategoryRepository>();

builder.Services.AddScoped<ICategoryRepository>(
    provider => provider.GetRequiredService<CategoryRepository>());

builder.Services.AddScoped<IRepository<Category>>(
    provider => provider.GetRequiredService<CategoryRepository>());

builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IPurchaseItemRepository, PurchaseItemRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

// ASP.NET Core Identity
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Identity Cookie Configuration
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

// MVC and Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// In-Memory Cache
builder.Services.AddMemoryCache();

// Session Configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// HTTP Request Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session middleware
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Splash}/{id?}");

app.MapRazorPages();

app.Run();
