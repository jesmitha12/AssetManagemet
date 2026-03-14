using AssetManagemetMT6.Models;

namespace AssetManagemetMT6.Services
{
    public interface ILoginService
    {
      Login AuthenticateUser(string username, string password);
    }
}
