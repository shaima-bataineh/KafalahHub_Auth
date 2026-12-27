using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository
{
    public interface INeedCategoryRepository
    {
        Task<List<NeedCategory>> GetAllAsync();
        Task<NeedCategory?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<List<NeedCategory>> GetByIdsAsync(List<int> ids);// Retrieves multiple need categories by their IDs in a single query.

        Task<NeedCategory> CreateAsync(NeedCategory category);
        Task UpdateAsync(NeedCategory category);
        Task<NeedCategory?> DeleteAsync(int id);

        Task<bool> IsUsedAsync(int id);


    }
}
