using AssetManagemetMT6.Models;
using AssetManagemetMT6.Repositories;

namespace AssetManagemetMT6.Services
{
    public class UserRegistrationServiceImpl:IUserRegistrationService
    {
        private readonly IUserRegistrationRepository _repo;

    public UserRegistrationServiceImpl(IUserRegistrationRepository repo)
    {
        _repo = repo;
    }

    public async Task<UserRegistration> RegisterUserAsync(UserRegistration userReg, Login login)
    {
        return await _repo.RegisterUserAsync(userReg, login);
    }
    }
}
