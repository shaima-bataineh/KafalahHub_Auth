using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;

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
        Task<NeedCategoryResponseDto> SetImageAsync(int id, FileUploadDto file);
        Task<NeedCategoryResponseDto> RemoveImageAsync(int id);

    }
}
