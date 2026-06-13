using DataAccess.Services;
using DomainModel.Models;
using DomainModel.ViewModels;
using GolpaMotor.Models.ViewModels.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GolpaMotor.Controllers
{
    public class UserManagementController : Controller
    {

        private readonly IUserRepository _userRepository;

        public UserManagementController(IUserRepository userRepository)
        {
            this._userRepository = userRepository;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<UserListItems> DbUsers = await _userRepository.GetAllUsers();
            IEnumerable<UserListItemsViewModel> userListViewModel = new List<UserListItemsViewModel>();
            if (DbUsers.Any())
            {
                userListViewModel = DbUsers.Select(u => new UserListItemsViewModel
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    RegisterDate = u.RegisterDate,
                    EmailAddress = u.EmailAddress,
                    Province = u.Province,
                    City = u.City,
                    PhoneNumber = u.PhoneNumber
                }).ToList();
            }
            return View(userListViewModel);
        }
    }
}
