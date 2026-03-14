using AssetManagemetMT6.Models;

namespace AssetManagemetMT6.Repositories
{
    public interface IUserRegistrationRepository
    {
            Task<UserRegistration> RegisterUserAsync(UserRegistration userReg, Login login);
    }
}
