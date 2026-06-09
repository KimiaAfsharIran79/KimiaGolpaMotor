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
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly GolpaMotorDbContext _db;

        public UserRepository(UserManager<ApplicationUser> userManager, GolpaMotorDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }


        public async Task<List<UserListItems>> GetAllUsers()
    {
        return await _userManager.Users
            .Select(u => new UserListItems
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
            return await _db.Cities.Where(c => c.ProvinceID == provinceId).ToListAsync();
        }
        public async Task<List<Province>> GetProvinces()
        {
            return await _db.Provinces.ToListAsync();
        }
    }
}
