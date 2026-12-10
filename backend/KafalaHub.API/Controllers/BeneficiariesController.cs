using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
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

        //get beneficiary by id
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<CreateBeneficiaryResponse>> GetBeneficiaryById(int id)
        {
            return Ok(await beneficiaryService.GetBeneficiaryByIdAsync(id));
        }


        [HttpPost]
        [Authorize(Roles = "Admin,CaseOfficer")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<CreateBeneficiaryResponse>> CreateBeneficiary([FromForm] CreateBeneficiaryFormRequest request)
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
            return CreatedAtAction(nameof(GetBeneficiaryById), new { id = created.Id }, created);
        }

        // GET /api/beneficiaries/15/details
        // get beneficiary details
        [HttpGet("{id:int}/details")]
        [AllowAnonymous]
        public async Task<ActionResult<BeneficiaryDetailsResponse>> GetBeneficiaryDetails(int id)
        {
            // Check whether the current user is an Admin or CaseOfficer

            var canViewAllStatuses = User.IsInRole("Admin") || User.IsInRole("CaseOfficer");

            var result = await beneficiaryService.GetDetailsByIdAsync(id, canViewAllStatuses);

            return Ok(result);
        }

        //GET api/beneficiares/12/history
        // Get beneficiary sponsorship and payment history
        [HttpGet("{id:int}/history")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<BeneficiaryHistoryResponse>> GetBeneficiaryHistory(int id)
        {
            var result = await beneficiaryService.GetHistoryByIdAsync(id);
            return Ok(result);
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
}
