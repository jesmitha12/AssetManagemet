using AssetManagemetMT6.Models;

namespace AssetManagemetMT6.Repositories
{
    public class UserRegistrationRepositoryImpl
    {
         private readonly AssetManagementContext _context;

    public UserRegistrationRepositoryImpl(AssetManagementContext context)
    {
        _context = context;
    }

    public async Task<UserRegistration> RegisterUserAsync(UserRegistration userReg, Login login)
    {
        // Step 1: Insert Login
        _context.Logins.Add(login);
        await _context.SaveChangesAsync();

        // Step 2: Link LoginId to UserRegistration
        userReg.LoginId = login.Id;
        _context.UserRegistrations.Add(userReg);
        await _context.SaveChangesAsync();

        return userReg;
    }

    }
}
