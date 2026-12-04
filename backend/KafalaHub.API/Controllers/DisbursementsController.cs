using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Service.Disbursements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisbursementsController(IDisbursementService disbursementService) : ControllerBase
    {

        [HttpGet]
        [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<PagedResultDto<DisbursementResponseDto>>> GetAll([FromQuery] DisbursementQueryDto query)
        {
            var result = await disbursementService.GetPagedAsync(query);
            return Ok(result);
        }


        [HttpGet("all")]
        [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<List<DisbursementResponseDto>>> GetAll()
        {
            var result = await disbursementService.GetAllAsync();
            return Ok(result);
        }
        [HttpPost]
        [Authorize(Roles = "CaseOfficer,Admin")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<DisbursementResponseDto>> RequestDisbursement([FromForm] CreateDisbursementFormRequest request)
        {

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var requestedById) || requestedById <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");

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

                var created = await disbursementService.RequestDisbursementAsync(dto, requestedById);

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
        }
        [HttpGet("{id:int}")]
        [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<DisbursementResponseDto>> GetById(int id)
        {
            var result = await disbursementService.GetByIdAsync(id);
            return Ok(result);
        }
        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DisbursementResponseDto>> Approve(int id, [FromBody] ApproveDisbursementDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var adminId) || adminId <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");
            var result = await disbursementService.ApproveDisbursementAsync(id, dto, adminId);
            return Ok(result);
        }

        [HttpPut("{id:int}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DisbursementResponseDto>> Reject(int id, [FromBody] RejectDisbursementDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var adminId) || adminId <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");
            var result = await disbursementService.RejectDisbursementAsync(id, dto, adminId);
            return Ok(result);
        }

        [HttpPut("{id:int}/pay")]
        [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<DisbursementResponseDto>> MarkAsPaid(int id)
        {
            var result = await disbursementService.MarkAsPaidAsync(id);
            return Ok(result);
        }
        [HttpGet("financial-summary")]
        [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<BeneficiaryFinancialSummaryDto>> GetFinancialSummary(int beneficiaryId, int needCategoryId)
        {
            var summary = await disbursementService.GetFinancialSummaryAsync(beneficiaryId, needCategoryId);
            return Ok(summary);
        }

        [HttpGet("beneficiary/{beneficiaryId:int}/sponsor/paid")]
        [Authorize(Roles = "Sponsor")]
        public async Task<ActionResult<ChildDisbursementsForSponsorDto>> GetPaidForSponsor(int beneficiaryId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var sponsorId) || sponsorId <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");


            var result = await disbursementService.GetPaidForSponsorAsync(beneficiaryId, sponsorId);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "CaseOfficer,Admin")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<DisbursementResponseDto>> Update(int id, [FromForm] CreateDisbursementFormRequest request)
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
                var dto = new UpdateDisbursementDto(
                    BeneficiaryId: request.BeneficiaryId,
                    NeedCategoryId: request.NeedCategoryId,
                    Amount: request.Amount,
                    Description: request.Description,
                    Invoice: fileDto
                );

                var updated = await disbursementService.UpdateDisbursementAsync(id, dto);
                return Ok(updated);
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await disbursementService.DeleteDisbursementAsync(id);
            return NoContent();
        }


    }



    public class CreateDisbursementFormRequest
    {

        public int BeneficiaryId { get; set; }
        public int NeedCategoryId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public IFormFile? Invoice { get; set; }
    }

}
