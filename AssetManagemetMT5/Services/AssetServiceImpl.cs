using AssetManagementMT6.Repositories;
using AssetManagemetMT6.Models;
using AssetManagemetMT6.Repositories;

namespace AssetManagementMT6.Services
{
    public class AssetServiceImpl : IAssetService
    {
        private readonly IAssetRepository _repo;

        // Repository injected via DI
        public AssetServiceImpl(IAssetRepository repo)
        {
            _repo = repo;
        }

        #region 1 - Get all assets
        public async Task<IEnumerable<AssetMaster>> GetAllAssetsAsync()
        {
            return await _repo.SelectAllAssetsAsync();
        }
        #endregion

        #region 2 - Get asset by Id
        public async Task<AssetMaster?> GetAssetByIdAsync(int id)
        {
            return await _repo.SelectAssetByIdAsync(id);
        }
        #endregion

        #region 3 - Create asset and return Id
        public async Task<int> CreateAssetAsync(AssetMaster asset)
        {
            // Business rule: ensure SerialNumber is not empty
            if (string.IsNullOrWhiteSpace(asset.AmSnumber))
                throw new ArgumentException("Serial number is required.");

            return await _repo.InsertAssetReturnIdAsync(asset);
        }
        #endregion

        #region 4 - Update asset by Id
        public async Task<bool> UpdateAssetAsync(int id, AssetMaster asset)
        {
            return await _repo.UpdateAssetByIdAsync(id, asset);
        }
        #endregion
    }
}
