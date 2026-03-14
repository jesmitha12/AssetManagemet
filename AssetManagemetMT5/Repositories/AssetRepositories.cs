
using AssetManagemetMT6.Models;
using AssetManagemetMT6.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementMT6.Repositories
{
    public class AssetRepositoryImpl : IAssetRepository
    {
        // Dependency injected DbContext
        private readonly AssetManagementContext _context;

        public AssetRepositoryImpl(AssetManagementContext context)
        {
            _context = context;
        }

        #region 1 - Select all assets
        public async Task<IEnumerable<AssetMaster>> SelectAllAssetsAsync()
        {
            if (_context != null)
            {
                return await _context.AssetMasters
                    .Include(a => a.AmAtype)   // eager load AssetType
                    .Include(a => a.AmMake)    // eager load Vendor
                    .Include(a => a.AmAd)      // eager load AssetDefinition
                    .ToListAsync();
            }
            return Enumerable.Empty<AssetMaster>();
        }
        #endregion

        #region 2 - Select asset by Id
        public async Task<AssetMaster?> SelectAssetByIdAsync(int id)
        {
            if (_context != null)
            {
                return await _context.AssetMasters
                    .Include(a => a.AmAtype)
                    .Include(a => a.AmMake)
                    .Include(a => a.AmAd)
                    .FirstOrDefaultAsync(a => a.AmId == id);
            }
            return null;
        }
        #endregion

        #region 3 - Insert asset and return Id
        public async Task<int> InsertAssetReturnIdAsync(AssetMaster asset)
        {
            if (_context != null)
            {
                await _context.AssetMasters.AddAsync(asset);
                await _context.SaveChangesAsync();
                return asset.AmId; // return generated primary key
            }
            return 0;
        }
        #endregion

        #region 4 - Update asset by Id
        public async Task<bool> UpdateAssetByIdAsync(int id, AssetMaster asset)
        {
            if (_context != null)
            {
                var existing = await _context.AssetMasters.FindAsync(id);
                if (existing == null) return false;

                // Update fields
                existing.AmModel = asset.AmModel;
                existing.AmSnumber = asset.AmSnumber;
                existing.AmWarranty = asset.AmWarranty;
                existing.AmTo = asset.AmTo;

                _context.AssetMasters.Update(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        #endregion
    }
}
