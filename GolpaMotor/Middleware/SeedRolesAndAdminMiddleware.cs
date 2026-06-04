using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DomainModel.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GolpaMotor.Middleware
{
    public class SeedRolesAndAdminMiddleware
    {
        private readonly RequestDelegate _next;
        private static bool _seeded = false;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);

        public SeedRolesAndAdminMiddleware(RequestDelegate next)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!_seeded)
            {
                await _semaphore.WaitAsync();
                try
                {
                    if (!_seeded)
                    {
                        var services = context.RequestServices;
                        var logger = services.GetRequiredService<ILogger<SeedRolesAndAdminMiddleware>>();
                        try
                        {
                            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                            var db = services.GetRequiredService<GolpaMotorDbContext>();
                            var config = services.GetRequiredService<IConfiguration>();

                            // Ensure default province and city exist for required FK values
                            var province = await db.Provinces.FirstOrDefaultAsync(p => p.Name == "DefaultProvince");
                            if (province == null)
                            {
                                province = new Province { Name = "DefaultProvince" };
                                db.Provinces.Add(province);
                                await db.SaveChangesAsync();
                            }

                            var city = await db.Cities.FirstOrDefaultAsync(c => c.Name == "DefaultCity" && c.ProvinceID == province.ProvinceID);
                            if (city == null)
                            {
                                city = new City { Name = "DefaultCity", ProvinceID = province.ProvinceID };
                                db.Cities.Add(city);
                                await db.SaveChangesAsync();
                            }

                            var roles = new[] { "Admin", "Employee", "Customer" };
                            foreach (var role in roles)
                            {
                                if (!await roleManager.RoleExistsAsync(role))
                                    await roleManager.CreateAsync(new IdentityRole(role));
                            }

                            var adminEmail = config["SeedAdmin:Email"] ?? "admin@golpamotor.local";
                            var adminPassword = config["SeedAdmin:Password"] ?? "Admin123!";

                            var admin = await userManager.FindByEmailAsync(adminEmail);
                            if (admin == null)
                            {
                                admin = new ApplicationUser
                                {
                                    UserName = adminEmail,
                                    Email = adminEmail,
                                    EmailConfirmed = true,
                                    FirstName = "System",
                                    LastName = "Administrator",
                                    ProvinceID = province.ProvinceID,
                                    CityID = city.CityID,
                                    IsActive = true,
                                    RegisterDate = DateTime.UtcNow
                                };

                                var result = await userManager.CreateAsync(admin, adminPassword);
                                if (result.Succeeded)
                                {
                                    await userManager.AddToRoleAsync(admin, "Admin");
                                }
                                else
                                {
                                    logger.LogError("Failed creating admin user: {Errors}", string.Join(";", result.Errors.Select(e => e.Description)));
                                }
                            }
                            else
                            {
                                if (!await userManager.IsInRoleAsync(admin, "Admin"))
                                    await userManager.AddToRoleAsync(admin, "Admin");
                            }

                            _seeded = true;
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "An error occurred seeding the DB.");
                        }
                    }
                }
                finally
                {
                    _semaphore.Release();
                }
            }

            await _next(context);
        }
    }

    public static class SeedRolesAndAdminMiddlewareExtensions
    {
        public static IApplicationBuilder UseSeedRolesAndAdmin(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SeedRolesAndAdminMiddleware>();
        }
    }
}
