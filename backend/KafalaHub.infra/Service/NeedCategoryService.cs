using FluentValidation;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using KafalaHub.Core.Storage;
using KafalaHub.Core.Storage;
using KafalaHub.Core.DTOs.Disbursement;
namespace KafalaHub.infra.Service
{
    public class NeedCategoryService(INeedCategoryRepository needCategoryRepository,
        IValidator<CreateNeedCategoryDto> validator,
        IValidator<UpdateNeedCategoryDto> updatevalidator, IFileStorageService fileStorage) : INeedCategoryService
    {
        public async Task<List<NeedCategoryResponseDto>> GetAllAsync()
        {
            var categories = await needCategoryRepository.GetAllAsync();
            return categories.Select(category => category.ToDto())
               .ToList();

        }

        public async Task<NeedCategoryResponseDto> GetByIdAsync(int id)
        {
            var category = await needCategoryRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Category {id} was not found");

            return category.ToDto();

            //return new NeedCategoryResponseDto(
            //    category.Id,
            //    category.Name,
            //    category.Description);
        }
        public async Task<NeedCategoryResponseDto> CreateAsync(CreateNeedCategoryDto dto)
        {
            await validator.ValidateAndThrowAsync(dto);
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

            return createdCategory.ToDto();

        }

        public async Task<NeedCategoryResponseDto> UpdateAsync(int id, UpdateNeedCategoryDto dto)
        {
            await updatevalidator.ValidateAndThrowAsync(dto);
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

            return category.ToDto();
            /* return new NeedCategoryResponseDto(
                 category.Id,
                 category.Name,
                 category.Description);
            */
        }

        public async Task<NeedCategoryResponseDto> DeleteAsync(int id)
        {
            var category = await needCategoryRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Category not found.");

            var isUsed = await needCategoryRepository.IsUsedAsync(id);

            if (isUsed)
                throw new ConflictException(
                    "Cannot delete this category because it is being used by other records.");

            await needCategoryRepository.DeleteAsync(id);
            fileStorage.DeleteFile(category.ImageUrl);

            return category.ToDto();
        }
        /* return new NeedCategoryResponseDto(
             category.Id,
             category.Name, 
             category.Description
             );
        */
        public async Task<NeedCategoryResponseDto> SetImageAsync(int id, FileUploadDto file)
        {
            var category = await needCategoryRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Category not found.");

            var oldUrl = category.ImageUrl;
            category.ImageUrl = await fileStorage.SaveCategoryImageAsync(file);
            await needCategoryRepository.UpdateAsync(category);
            fileStorage.DeleteFile(oldUrl);   // remove the replaced file

            return category.ToDto();
        }

        public async Task<NeedCategoryResponseDto> RemoveImageAsync(int id)
        {
            var category = await needCategoryRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Category not found.");

            var oldUrl = category.ImageUrl;
            category.ImageUrl = null;
            await needCategoryRepository.UpdateAsync(category);
            fileStorage.DeleteFile(oldUrl);

            return category.ToDto();
        }




    }


}
