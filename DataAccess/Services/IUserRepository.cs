using DomainModel.Models;
using DomainModel.ViewModels;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Services
{
    public interface IUserRepository
    {
        Task<List<Province>> GetProvinces();
        Task<List<City>> GetCitiesByProvinceId(int provinceId);
        Task<List<UserListItems>> GetAllUsers();
      
    }
}
