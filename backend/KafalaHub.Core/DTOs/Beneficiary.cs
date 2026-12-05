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

}

