using KafalaHub.Core.Enums;

namespace KafalaHub.Core.DTOs.Beneficiary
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

    //F-R 11 info beneficary page
    public record BeneficiaryDetailsResponse(
        int Id,
        string FirstName,
        int Age,
        string City,
        string Story,
        string? PhotoUrl,
        decimal MonthlyNeed,
        List<NeedCategoryResponse> Needs
        );

    //return category data
    public record NeedCategoryResponse(
        int Id,
        string Name,
        string? Description
        );

}

