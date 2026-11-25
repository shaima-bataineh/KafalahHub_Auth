using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Mappings
{
   public static class NeedCategoryMappings
    {
        public static NeedCategoryResponseDto ToDto(this NeedCategory category) //  needcategory نوعه object تسمح لنا باستدعاء الميثود مباشرة من أي this 
        {
            return new NeedCategoryResponseDto(category.Id,category.Name,category.Description);
        }
    }
}
