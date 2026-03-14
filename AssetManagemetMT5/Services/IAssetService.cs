using AssetManagemetMT6.Models;

namespace AssetManagementMT6.Services
{
    public interface IAssetService
    {
        #region 1 - Get all assets
        Task<IEnumerable<AssetMaster>> GetAllAssetsAsync();
        #endregion

        #region 2 - Get asset by Id
        Task<AssetMaster?> GetAssetByIdAsync(int id);
        #endregion

        #region 3 - Create asset and return Id
        Task<int> CreateAssetAsync(AssetMaster asset);
        #endregion

        #region 4 - Update asset by Id
        Task<bool> UpdateAssetAsync(int id, AssetMaster asset);
        #endregion
    }
}
