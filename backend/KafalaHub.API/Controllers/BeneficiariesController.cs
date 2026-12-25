
using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BeneficiariesController(IBeneficiaryService beneficiaryService) : ControllerBase
    {
        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // FR-08: Get beneficiary by ID (Staff only)
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<CreateBeneficiaryResponse>> GetBeneficiaryById(int id)
        {
            return Ok(await beneficiaryService.GetBeneficiaryByIdAsync(id));
        }

        // FR-08: Create a new beneficiary
        [HttpPost]
        [Authorize(Roles = "Admin,CaseOfficer")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<CreateBeneficiaryResponse>> CreateBeneficiary(
            [FromForm] CreateBeneficiaryFormRequest request)
        {
            var beneficiaryRequest = new CreateBeneficiaryRequest(
                request.FullName,
                request.FirstName,
                request.DateOfBirth,
                request.Gender,
                request.City,
                request.GuardianName,
                request.GuardianPhone,
                request.SchoolGrade,
                request.Story,
                request.MonthlyNeed,
                request.NeedCategoryIds
            );

            FileUploadDto? photo = null;

            if (request.Photo != null)
            {
                photo = new FileUploadDto(
                    request.Photo.OpenReadStream(),
                    request.Photo.FileName,
                    request.Photo.ContentType,
                    request.Photo.Length
                );
            }

            var created = await beneficiaryService.CreateBeneficiaryAsync(
                CurrentUserId,
                beneficiaryRequest,
                photo
            );

            return CreatedAtAction(
                nameof(GetBeneficiaryById),
                new { id = created.Id },
                created
            );
        }

        // FR-09: Get public list of waiting beneficiaries
        [HttpGet("public")]
        [AllowAnonymous]
        public async Task<ActionResult<PagedResultDto<PublicBeneficiaryResponse>>>
            GetWaitingBeneficiaries(
                [FromQuery] GetWaitingBeneficiariesRequest request,
                CancellationToken ct)
        {
            var result = await beneficiaryService.GetWaitingBeneficiariesAsync(
                request,
                ct
            );

            return Ok(result);
        }

        //10
        [HttpGet]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<List<BeneficiaryListResponse>>> GetAllBeneficiaries(
            [FromQuery] BeneficiaryStatus? status, CancellationToken ct = default)
        {
            var result = await beneficiaryService.GetAllBeneficiariesAsync(status, ct);
            return Ok(result);
        }
        //get/api/Beneficiaries/lookup
        // Get beneficiaries for Disbursement lookup
        [HttpGet("lookup")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<List<BeneficiaryLookupResponse>>> GetBeneficiariesForLookup(
            CancellationToken ct)
        {
            var beneficiaries = await beneficiaryService.GetBeneficiariesForLookupAsync(ct);

            return Ok(beneficiaries);
        }

        //PUT /api/Beneficiaries/{id}/status

        // FR-10: Update beneficiary status
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<IActionResult> UpdateBeneficiaryStatus(int id, [FromBody] UpdateBeneficiaryStatusRequest request,
            CancellationToken ct)
        {
            await beneficiaryService.UpdateBeneficiaryStatusAsync(
                id,
                request,
                ct
            );

            return NoContent();
        }

        // FR-11: Get beneficiary details
        [HttpGet("{id:int}/details")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBeneficiaryDetails(int id)
        {
            // Check if the current user is staff
            var isStaff = User.IsInRole("Admin") || User.IsInRole("CaseOfficer");

            if (isStaff)
            {
                var staffResult = await beneficiaryService.GetStaffDetailsByIdAsync(id);
                return Ok(staffResult);
            }

            // visitor and sponsors
            var publicResult = await beneficiaryService.GetPublicDetailsByIdAsync(id);

            return Ok(publicResult);

        }

        // FR-11: Get beneficiary sponsorship and payment history
        [HttpGet("{id:int}/history")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<BeneficiaryHistoryResponse>>
            GetBeneficiaryHistory(int id)
        {
            var result = await beneficiaryService.GetHistoryByIdAsync(id);

            return Ok(result);
        }

        // PATCH /api/Beneficiaries/{id}
        [HttpPatch("{id:int}")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateBeneficiary(
            int id,
            [FromForm] UpdateBeneficiaryFormRequest request,
            CancellationToken ct)
        {
            var beneficiaryRequest = new UpdateBeneficiaryRequest(
                request.FullName,
                request.FirstName,
                request.DateOfBirth,
                request.Gender,
                request.City,
                request.GuardianName,
                request.GuardianPhone,
                request.SchoolGrade,
                request.Story,
                request.MonthlyNeed,
                request.NeedCategoryIds
            );

            FileUploadDto? photo = null;

            if (request.Photo is not null)
            {
                photo = new FileUploadDto(
                    request.Photo.OpenReadStream(),
                    request.Photo.FileName,
                    request.Photo.ContentType,
                    request.Photo.Length
                );
            }

            await beneficiaryService.UpdateBeneficiaryAsync(
                id,
                beneficiaryRequest,
                photo,
                ct
            );

            return NoContent();
        }
    }
        public class CreateBeneficiaryFormRequest
        {
            public string FullName { get; set; } = "";
            public string FirstName { get; set; } = "";
            public DateOnly DateOfBirth { get; set; }
            public Gender Gender { get; set; }
            public string City { get; set; } = "";
            public string GuardianName { get; set; } = "";
            public string GuardianPhone { get; set; } = "";
            public string SchoolGrade { get; set; } = "";
            public string Story { get; set; } = "";
            public decimal MonthlyNeed { get; set; }
            public List<int> NeedCategoryIds { get; set; } = new();
            public IFormFile? Photo { get; set; }
        }

        public class UpdateBeneficiaryFormRequest
        {
            public string? FullName { get; set; }
            public string? FirstName { get; set; }
            public DateOnly? DateOfBirth { get; set; }
            public Gender? Gender { get; set; }
            public string? City { get; set; }
            public string? GuardianName { get; set; }
            public string? GuardianPhone { get; set; }
            public string? SchoolGrade { get; set; }
            public string? Story { get; set; }
            public decimal? MonthlyNeed { get; set; }
            public List<int>? NeedCategoryIds { get; set; }
            public IFormFile? Photo { get; set; }
        }

    
}
