using KafalaHub.Core.Enums;

namespace KafalaHub.Core.DTOs
{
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

    public record CreateBeneficiaryResponse(int Id, string FullName, string FirstName,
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

    // This DTO is used to return public information about a beneficiary without exposing sensitive details
    public record PublicBeneficiaryResponse(
        int Id,
        string FirstName,
        int Age,
        string City,
        string Story,
        string? PhotoUrl);

    public record GetWaitingBeneficiariesRequest(
       int PageNumber =1,
       int PageSize =10,
       string? City=null,
       int? MinAge = null,
       int? MaxAge = null,
       Gender? Gender = null,
       int? NeedCategoryId = null,
       BeneficiarySortBy SortBy = BeneficiarySortBy.Newest
       );
    public record PagedResponse<T>(
        List<T> Items,
        int PageNumber,
        int PageSize,
        int TotalCount,
        int TotalPages
        );

}

