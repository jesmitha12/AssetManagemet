using AssetManagemetMT6.Models;

namespace AssetManagemetMT6.Repositories
{
    public interface ILoginRepository
    {
       public Login AuthenticateUser(string username, string password);
    }
}
