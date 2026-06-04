using System;
using System.Linq;
using System.Threading.Tasks;
using DomainModel.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GolpaMotor.Services
{
    public class DatabaseSeeder : IDatabaseSeeder
    {
        private readonly ILogger<DatabaseSeeder> _logger;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly GolpaMotorDbContext _db;
        private readonly IConfiguration _config;

        public DatabaseSeeder(
            ILogger<DatabaseSeeder> logger,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            GolpaMotorDbContext db,
            IConfiguration config)
        {
            _logger = logger;
            _roleManager = roleManager;
            _userManager = userManager;
            _db = db;
            _config = config;
        }

        public async Task SeedAsync()
        {
            try
            {
                // Ensure default province and city exist for required FK values
                var province = await _db.Provinces.FirstOrDefaultAsync(p => p.Name == "DefaultProvince");
                if (province == null)
                {
                    province = new Province { Name = "DefaultProvince" };
                    _db.Provinces.Add(province);
                    await _db.SaveChangesAsync();
                }

                var city = await _db.Cities.FirstOrDefaultAsync(c => c.Name == "DefaultCity" && c.ProvinceID == province.ProvinceID);
                if (city == null)
                {
                    city = new City { Name = "DefaultCity", ProvinceID = province.ProvinceID };
                    _db.Cities.Add(city);
                    await _db.SaveChangesAsync();
                }

                var roles = new[] { "Admin", "Employee", "Customer" };
                foreach (var role in roles)
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                        await _roleManager.CreateAsync(new IdentityRole(role));
                }

                var adminEmail = _config["SeedAdmin:Email"] ?? "admin@golpamotor.local";
                var adminPassword = _config["SeedAdmin:Password"] ?? "Admin123!";

                var admin = await _userManager.FindByEmailAsync(adminEmail);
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

                    var result = await _userManager.CreateAsync(admin, adminPassword);
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(admin, "Admin");
                    }
                    else
                    {
                        _logger.LogError("Failed creating admin user: {Errors}", string.Join(";", result.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    if (!await _userManager.IsInRoleAsync(admin, "Admin"))
                        await _userManager.AddToRoleAsync(admin, "Admin");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }
    }
}
