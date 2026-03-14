using AssetManagemetMT6.Models;
using AssetManagemetMT6.Repositories;

public class LoginRepositoryImpl : ILoginRepository
{
    private readonly AssetManagementContext _context;

    public LoginRepositoryImpl(AssetManagementContext context)
    {
        _context = context;
    }

    public Login AuthenticateUser(string username, string password)
    {
        return _context.Logins
            .FirstOrDefault(u => u.Username == username && u.PasswordHash == password);
    }
}