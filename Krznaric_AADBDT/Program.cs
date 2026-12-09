using Krznaric_AADBDT.Data;
using Krznaric_AADBDT.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using Krznaric_AADBDT.Patterns.Factory_Method;
using Krznaric_AADBDT.Patterns.Adapter;
using Krznaric_AADBDT.Patterns.Facade;
using Krznaric_AADBDT.Patterns.Observer;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
var connectionString = builder.Configuration.GetConnectionString("AppDbContextConnection") ?? throw new InvalidOperationException("Connection string 'AppDbContextConnection' not found.");

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<IPackageLimitFactory, PackageLimitFactory>();
builder.Services.AddScoped<IPhotoStorage, LocalPhotoStorageAdapter>();
builder.Services.AddScoped<IPhotoFacade, PhotoFacade>();
builder.Services.AddScoped<IActionSubject, ActionSubject>();
builder.Services.AddScoped<LoggerObserver>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={Path.Combine(builder.Environment.ContentRootPath, "app.db")}"));


builder.Services.AddDefaultIdentity<AppUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        IConfigurationSection googleAuthSection = config.GetSection("Authentication:Google");
        options.ClientId = googleAuthSection["ClientId"] ?? string.Empty;
        options.ClientSecret = googleAuthSection["ClientSecret"] ?? string.Empty;
    })
    .AddGitHub(options =>
    {
        IConfigurationSection githubAuthSection = config.GetSection("Authentication:GitHub");
        options.ClientId = githubAuthSection["ClientId"] ?? string.Empty;
        options.ClientSecret = githubAuthSection["ClientSecret"] ?? string.Empty;
    });

//
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Photo}/{action=Index}/{id?}");

app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

    // create Admin role if it doesn't exist
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // assign admin to admin email
    var adminEmail = "admin@test.com";
    var user = await userManager.FindByEmailAsync(adminEmail);

    if (user != null && !await userManager.IsInRoleAsync(user, "Admin"))
    {
        await userManager.AddToRoleAsync(user, "Admin");
    }
}

app.Run();
