using DataAccess.Services;
using DomainModel.Models;
using DomainModel.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly GolpaMotorDbContext db;

        public UserRepository(UserManager<ApplicationUser> userManager, GolpaMotorDbContext db)
        {
            userManager = userManager;
            db = db;
        }

        public async Task<List<UserListItem>> GetAllUsers()
    {
        return await userManager.Users
            .Select(u => new UserListItem
            {
                UserId = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                RegisterDate = u.RegisterDate,
                Province = u.Province.Name,
                EmailAddress=u.Email,
                City = u.City.Name,
                PhoneNumber = u.PhoneNumber
            })
            .ToListAsync();
    }
        public async Task<List<City>> GetCitiesByProvinceId(int provinceId)
        {
            return await db.Cities.Where(c => c.ProvinceID == provinceId).ToListAsync();
        }
        public async Task<List<Province>> GetProvinces()
        {
            return await db.Provinces.ToListAsync();
        }
    }
}
