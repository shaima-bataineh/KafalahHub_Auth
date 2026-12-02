using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Service.Disbursements;
using Microsoft.AspNetCore.Authorization;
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
            var result = await disbursementService.GetPagedAsync(query);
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
                var created = await disbursementService.RequestDisbursementAsync(dto, request.RequestedById);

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
        [HttpPut("{id:int}/approve")]
        // TODO: Uncomment when JWT Auth is ready
        // [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DisbursementResponseDto>> Approve(
            int id,
            [FromQuery] int adminId, // TODO: Remove and use GetCurrentUserId() when JWT Auth is ready
            [FromBody] ApproveDisbursementDto dto)
        {

            var result = await disbursementService.ApproveDisbursementAsync(id, dto, adminId);
            return Ok(result);
        }

        [HttpPut("{id:int}/reject")]
        // TODO: Uncomment when JWT Auth is ready
        // [Authorize(Roles = "Admin")]
        public async Task<ActionResult<DisbursementResponseDto>> Reject(
            int id,
            [FromQuery] int adminId, // TODO: Remove and use GetCurrentUserId() when JWT Auth is ready
            [FromBody] RejectDisbursementDto dto)
        {
            var result = await disbursementService.RejectDisbursementAsync(id, dto, adminId);
            return Ok(result);
        }

        [HttpPut("{id:int}/pay")]
        // TODO: Uncomment when JWT Auth is ready
        // [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<DisbursementResponseDto>> MarkAsPaid(int id)
        {
            var result = await disbursementService.MarkAsPaidAsync(id);
            return Ok(result);
        }
        [HttpGet("financial-summary")]
        // TODO: Uncomment when JWT Auth is ready
        // [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<BeneficiaryFinancialSummaryDto>> GetFinancialSummary(int beneficiaryId, int needCategoryId)
        {
            var summary = await disbursementService.GetFinancialSummaryAsync(beneficiaryId, needCategoryId);
            return Ok(summary);
        }

        [HttpGet("beneficiary/{beneficiaryId:int}/sponsor/{sponsorId:int}/paid")]
        //[Authorize(Roles = "Sponsor")]
        public async Task<ActionResult<ChildDisbursementsForSponsorDto>> GetPaidForSponsor(int beneficiaryId, int sponsorId)
        {
            //var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //if (!int.TryParse(userIdClaim, out var sponsorId) || sponsorId <= 0)
            //    return Unauthorized("Invalid or missing user identifier in token.");


            var result = await disbursementService.GetPaidForSponsorAsync(beneficiaryId, sponsorId);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        //[Authorize(Roles = "CaseOfficer,Admin")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<DisbursementResponseDto>> Update(int id,[FromForm] CreateDisbursementFormRequest request)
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
        //[Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await disbursementService.DeleteDisbursementAsync(id);
            return NoContent();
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
