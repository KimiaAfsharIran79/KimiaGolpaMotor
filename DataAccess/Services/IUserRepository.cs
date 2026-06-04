using DomainModel.Models;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Services
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> FindByIdAsync(string id);

        Task<ApplicationUser?> FindByEmailAsync(string email);

        Task<IdentityResult> CreateAsync(ApplicationUser user, string? password = null);

        Task<IdentityResult> UpdateAsync(ApplicationUser user);

        Task<IdentityResult> DeleteAsync(ApplicationUser user);

        Task<bool> CheckPasswordAsync(ApplicationUser user, string password);

        Task<IList<string>> GetRolesAsync(ApplicationUser user);

        Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role);

        Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user);

        Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token);

        Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user);

        Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword);
    }
}
