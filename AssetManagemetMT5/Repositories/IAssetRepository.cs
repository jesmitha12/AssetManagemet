using AssetManagemetMT6.Models;

namespace AssetManagemetMT6.Repositories
{
    public interface IAssetRepository
    {
        
        #region 1 - Select all assets
        Task<IEnumerable<AssetMaster>> SelectAllAssetsAsync();
        #endregion

        #region 2 - Select asset by Id
        Task<AssetMaster?> SelectAssetByIdAsync(int id);
        #endregion

        #region 3 - Insert asset and return Id
        Task<int> InsertAssetReturnIdAsync(AssetMaster asset);
        #endregion

        #region 4 - Update asset by Id
        Task<bool> UpdateAssetByIdAsync(int id, AssetMaster asset);
        #endregion

        
        
    }
}
