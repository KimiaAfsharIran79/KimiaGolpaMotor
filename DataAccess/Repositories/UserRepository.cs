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

        public UserRepository(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }


public async Task<List<UserListItems>> GetAllUsers()
    {
        return await _userManager.Users
            .Select(u => new UserListItems
            {
                FirstName = u.FirstName,
                LastName = u.LastName,
                RegisterDate = u.RegisterDate,
                Province = u.Province.Name,
                City = u.City.Name,
                PhoneNumber = u.PhoneNumber
            })
            .ToListAsync();
    }

    public IEnumerable<ApplicationUser> ToDbModel()
        {
            throw new NotImplementedException();
        }


        public IEnumerable<UserListItems> ToViewModel(IEnumerable<ApplicationUser> dbUsers)
        {
            throw new NotImplementedException();
        }

    }
}
