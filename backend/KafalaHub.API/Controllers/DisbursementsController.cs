using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Service.Disbursements;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisbursementsController(IDisbursementService disbursementService) : ControllerBase
    {

        [HttpGet]
        // TODO: Uncomment when JWT Auth is ready
        // [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<PagedResultDto<DisbursementResponseDto>>> GetAll(
[FromQuery] DisbursementQueryDto query,
CancellationToken ct)
        {
            var result = await disbursementService.GetPagedAsync(query, ct);
            return Ok(result);
        }


        [HttpGet("all")]
        // TODO: Uncomment when JWT Auth is ready
        // [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<List<DisbursementResponseDto>>> GetAll()
        {
            var result = await disbursementService.GetAllAsync();
            return Ok(result);
        }
        [HttpPost]
        // TODO: Uncomment when JWT Auth is ready
        // [Authorize(Roles = "CaseOfficer,Admin")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<DisbursementResponseDto>> RequestDisbursement(
        [FromForm] CreateDisbursementFormRequest request,
        CancellationToken ct)
        {
            Stream? stream = null;
            FileUploadDto? fileDto = null;

            if (request.Invoice is not null)
            {
                stream = request.Invoice.OpenReadStream();
                fileDto = new FileUploadDto(
                    Content: stream,
                    FileName: request.Invoice.FileName,
                    ContentType: request.Invoice.ContentType,
                    Length: request.Invoice.Length
                );
            }

            await using (stream)
            {
                var dto = new CreateDisbursementDto(
                    BeneficiaryId: request.BeneficiaryId,
                    NeedCategoryId: request.NeedCategoryId,
                    Amount: request.Amount,
                    Description: request.Description,
                    Invoice: fileDto
                );

                // TODO: Replace request.RequestedById with GetCurrentUserId() when JWT Auth is ready
                var created = await disbursementService.RequestDisbursementAsync(dto, request.RequestedById, ct);

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
        }
        [HttpGet("{id:int}")]
        // TODO: Uncomment when JWT Auth is ready
        // [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<DisbursementResponseDto>> GetById(int id)
        {
            var result = await disbursementService.GetByIdAsync(id);
            return Ok(result);
        }



    }



public class CreateDisbursementFormRequest
{
    // TODO: Remove RequestedById when JWT Auth is ready
    public int RequestedById { get; set; }
    public int BeneficiaryId { get; set; }
    public int NeedCategoryId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public IFormFile? Invoice { get; set; }
}     

}
