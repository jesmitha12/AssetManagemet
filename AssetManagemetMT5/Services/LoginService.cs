using AssetManagemetMT6.Models;
using AssetManagemetMT6.Repositories;

namespace AssetManagemetMT6.Services
{
    public class LoginService:ILoginService
    {
         private readonly ILoginRepository _repo;

    public LoginService(ILoginRepository repo)
    {
        _repo = repo;
    }

    public Login AuthenticateUser(string username, string password)
    {
        return _repo.AuthenticateUser(username, password);
    }

    }
}
