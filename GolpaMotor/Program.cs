using DomainModel.Models;
using Microsoft.AspNetCore.Identity;
using DataAccess.Services;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories;
using GolpaMotor.Middleware;
using Microsoft.Extensions.FileProviders;
using System.IO;
using GolpaMotor.Services;
using GolpaMotor.HostedServices;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<GolpaMotorDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<GolpaMotorDbContext>()

.AddDefaultTokenProviders();

builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, GolpaMotor.Services.EmailSender>();

builder.Services.AddRazorPages();

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

builder.Services.AddHostedService<DatabaseSeederHostedService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();

app.UseStaticFiles();

var fontProvider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
fontProvider.Mappings[".woff2"] = "font/woff2";
fontProvider.Mappings[".woff"]  = "font/woff";
fontProvider.Mappings[".ttf"]   = "font/ttf";
fontProvider.Mappings[".otf"]   = "font/otf";

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(Path.Combine(app.Environment.WebRootPath, "fonts")),
    RequestPath = "/fonts",
    ContentTypeProvider = fontProvider
});

//app.UseStaticFiles(new StaticFileOptions
//{   
//    // Ensure the Images directory exists so PhysicalFileProvider won't throw
//    var imagesPath = Path.Combine(app.Environment.ContentRootPath, "Images");
//    if (!System.IO.Directory.Exists(imagesPath))
//    {
//        System.IO.Directory.CreateDirectory(imagesPath);
//    }
//    FileProvider = new PhysicalFileProvider(imagesPath),
//    RequestPath = "/images"
//});

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
