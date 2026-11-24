using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Service
{
    public interface INeedCategoryService
    {
        Task<List<NeedCategoryResponseDto>> GetAllAsync();
        Task<NeedCategoryResponseDto> GetByIdAsync(int id);
        Task<NeedCategoryResponseDto> CreateAsync(CreateNeedCategoryDto dto);
        Task<NeedCategoryResponseDto> UpdateAsync(
            int id, UpdateNeedCategoryDto dto);
        Task<NeedCategoryResponseDto> DeleteAsync(int id);

    }
}
