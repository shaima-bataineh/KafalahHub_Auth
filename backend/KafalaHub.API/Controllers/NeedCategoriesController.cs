using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Service;
using KafalaHub.infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NeedCategoriesController(INeedCategoryService categoryService) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<NeedCategoryResponseDto>>> GetAll()
        {
            var categories = await categoryService.GetAllAsync();
            return Ok(categories);
        }
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<NeedCategoryResponseDto>> GetById(int id)
        {
            var category = await categoryService.GetByIdAsync(id);
            return Ok(category);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<NeedCategoryResponseDto>> Create(CreateNeedCategoryDto dto)
        {
            var created = await categoryService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById),
                new { id = created.Id }, created
        );
        }
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Update(int id, UpdateNeedCategoryDto dto)
        {
            await categoryService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            await categoryService.DeleteAsync(id);
            return NoContent();
        }
        [HttpPut("{id:int}/image")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<NeedCategoryResponseDto>> SetImage(int id, IFormFile image)
        {
            if (image is null) throw new InvalidFileException("Image file is required.");

            await using var stream = image.OpenReadStream();
            var file = new FileUploadDto(stream, image.FileName, image.ContentType, image.Length);
            return Ok(await categoryService.SetImageAsync(id, file));
        }

        [HttpDelete("{id:int}/image")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<NeedCategoryResponseDto>> RemoveImage(int id)
            => Ok(await categoryService.RemoveImageAsync(id));
    }
}
