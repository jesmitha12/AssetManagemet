using AssetManagemetMT6.Models;

namespace AssetManagemetMT6.Services
{
    public interface IUserRegistrationService
    {
            Task<UserRegistration> RegisterUserAsync(UserRegistration userReg, Login login);
    }
}
