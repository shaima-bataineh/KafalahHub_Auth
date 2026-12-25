
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.DTOs.Beneficiary
{
    // FR-08: Request to create a beneficiary
    public record CreateBeneficiaryRequest(
        string FullName,
        string FirstName,
        DateOnly DateOfBirth,
        Gender Gender,
        string City,
        string GuardianName,
        string GuardianPhone,
        string SchoolGrade,
        string Story,
        decimal MonthlyNeed,
        List<int> NeedCategoryIds
    );

    // FR-08: Response after creating a beneficiary
    public record CreateBeneficiaryResponse(
        int Id,
        string FullName,
        string FirstName,
        DateOnly DateOfBirth,
        Gender Gender,
        string City,
        string GuardianName,
        string GuardianPhone,
        string SchoolGrade,
        string Story,
        decimal MonthlyNeed,
        List<int> NeedCategoryIds,
        BeneficiaryStatus Status,
        string? PhotoUrl
    );

    // FR-09: Public information about waiting beneficiaries
    public record PublicBeneficiaryResponse(
        int Id,
        string FirstName,
        int Age,
        string City,
        string Story,
        string? PhotoUrl,
        BeneficiaryStatus Status
    );

    // FR-11: Beneficiary details page
    // Details visible to visitors and sponsors
    public record PublicBeneficiaryDetailsResponse(
        int Id,
        string FirstName,
        int Age,
        string City,
        string Story,
        string? PhotoUrl,
        decimal MonthlyNeed,
        List<NeedCategoryResponse> Needs
    );

    // Details visible to Admin and CaseOfficer
    public record BeneficiaryStaffDetailsResponse(
        int Id,
        string FullName,
        int Age,
        string City,
        string Story,
        string? PhotoUrl,
        decimal MonthlyNeed,
        string Status,
        List<NeedCategoryResponse> Needs
    );

    // FR-11: Need category information
    public record NeedCategoryResponse(
        int Id,
        string Name,
        string? Description
    );

    // FR9 Request for filtering and pagination
    public record GetWaitingBeneficiariesRequest(
        int PageNumber = 1,
        int PageSize = 10,
        string? City = null,
        int? MinAge = null,
        int? MaxAge = null,
        Gender? Gender = null,
        int? NeedCategoryId = null,
        BeneficiarySortBy SortBy = BeneficiarySortBy.Newest
    );
    //10
    public record BeneficiaryListResponse(
        int Id,
        string FullName,
        string FirstName,
        DateOnly DateOfBirth,
        Gender Gender,
        string City,
        string GuardianName,
        string GuardianPhone,
        string SchoolGrade,
        string Story,
        decimal MonthlyNeed,
        List<BeneficiaryNeedCategoryDto> NeedCategories,

        BeneficiaryStatus Status,
        string? PhotoUrl
        );
    public record BeneficiaryNeedCategoryDto(
        int Id,
        string Name
        );

    // change status from inactive --> waiting -->inactive
    public record UpdateBeneficiaryStatusRequest(
    BeneficiaryStatus Status
);
    //lookup
    public record BeneficiaryLookupResponse(int Id, string FullName);
}

// need to update info of beneficiary
// Request to update beneficiary information
public record UpdateBeneficiaryRequest(
    string? FullName,
    string? FirstName,
    DateOnly? DateOfBirth,
    Gender? Gender,
    string? City,
    string? GuardianName,
    string? GuardianPhone,
    string? SchoolGrade,
    string? Story,
    decimal? MonthlyNeed,
    List<int>? NeedCategoryIds
);