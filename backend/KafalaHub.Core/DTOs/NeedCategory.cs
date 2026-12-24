namespace KafalaHub.Core.DTOs
{

        public record CreateNeedCategoryDto(string Name, string? Description);
        public record UpdateNeedCategoryDto(string Name, string? Description);
        public record NeedCategoryResponseDto(int Id, string Name, string? Description, string? ImageUrl);

}
