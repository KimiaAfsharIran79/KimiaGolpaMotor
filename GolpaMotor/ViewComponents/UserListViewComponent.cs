using Microsoft.AspNetCore.Mvc;
using GolpaMotor.Models.ViewModels.UserManagement;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GolpaMotor.ViewComponents
{
    public class UserListViewComponent : ViewComponent
    {
        public Task<IViewComponentResult> InvokeAsync(IEnumerable<UserListItems>? users)
        {
            var model = users ?? new List<UserListItems>();
            return Task.FromResult(View(model) as IViewComponentResult);
        }
    }
}
