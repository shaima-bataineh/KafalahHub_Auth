using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;

namespace KafalaHub.infra.Service
{
    public class NeedCategoryService(INeedCategoryRepository needCategoryRepository) : INeedCategoryService
    {
        public async Task<List<NeedCategoryResponseDto>> GetAllAsync()
        {
            var categories = await needCategoryRepository.GetAllAsync();
            return categories.Select(c => new NeedCategoryResponseDto(
               c.Id,
            c.Name,
            c.Description
                )).ToList();

        }

        public async Task<NeedCategoryResponseDto> GetByIdAsync(int id)
        {
            var category = await needCategoryRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Category {id} was not found");
            return new NeedCategoryResponseDto(
                category.Id,
                category.Name,
                category.Description);
        }
        public async Task<NeedCategoryResponseDto> CreateAsync(CreateNeedCategoryDto dto)
        {
            var categories = await needCategoryRepository.GetAllAsync();
            if (categories.Any(c => c.Name == dto.Name))
            {
                throw new ConflictException("A category with this name already exists.");
            }

            var category = new NeedCategory
            {
                Name = dto.Name,
                Description = dto.Description
            };
            var createdCategory = await needCategoryRepository.CreateAsync(category);

            return new NeedCategoryResponseDto(
                createdCategory.Id, createdCategory.Name, createdCategory.Description);

        }

        public async Task<NeedCategoryResponseDto> UpdateAsync(int id, UpdateNeedCategoryDto dto)
        {
            var category = await needCategoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                throw new NotFoundException("Category not found.");
            }

            var categories = await needCategoryRepository.GetAllAsync();

            if (categories.Any(c =>
                c.Id != id &&
                c.Name == dto.Name))
            {
                throw new ConflictException(
                    "A category with this name already exists.");
            }

            category.Name = dto.Name;
            category.Description = dto.Description;

            await needCategoryRepository.UpdateAsync(category);

            return new NeedCategoryResponseDto(
                category.Id,
                category.Name,
                category.Description);
        }

        public async Task<NeedCategoryResponseDto> DeleteAsync(int id)
        {
            var category = await needCategoryRepository.DeleteAsync(id);
            if (category == null)
            {
                throw new NotFoundException("Category not found");
            }

            var isUsed = await needCategoryRepository.IsUsedAsync(id);

            if(isUsed)
            {
                throw new ConflictException("Cannot delete this category because it is being used by other records");

            }
            await needCategoryRepository.DeleteAsync(id);

            return new NeedCategoryResponseDto(
                category.Id,
                category.Name, 
                category.Description
                );





        }

 
    }
}
