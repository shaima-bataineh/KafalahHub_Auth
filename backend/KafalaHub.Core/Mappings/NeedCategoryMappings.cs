using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Mappings
{
    public static class NeedCategoryMappings
    {
        public static NeedCategoryResponseDto ToDto(this NeedCategory category)
        {
            return new NeedCategoryResponseDto(category.Id, category.Name, category.Description, category.ImageUrl);
        }
    }
}
