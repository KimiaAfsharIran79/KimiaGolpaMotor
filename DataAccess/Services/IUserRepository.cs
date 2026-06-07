using DomainModel.Models;
using DomainModel.ViewModels;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Services
{
    public interface IUserRepository
    {
        IEnumerable<UserListItems> ToViewModel(IEnumerable<ApplicationUser> dbUsers);
        IEnumerable<ApplicationUser> ToDbModel();
        Task<List<UserListItems>> GetAllUsers();
      
    }
}
