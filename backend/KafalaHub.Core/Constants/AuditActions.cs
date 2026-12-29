namespace KafalaHub.Core.Constants;

public static class AuditActions
{
    public const string RoleChanged = "RoleChanged";
    public const string AccountDeactivated = "AccountDeactivated";
    public const string AccountActivated = "AccountActivated";
    public const string BeneficiaryEdited = "BeneficiaryEdited";
    public const string SponsorshipApproved = "SponsorshipApproved";
    public const string SponsorshipRejected = "SponsorshipRejected";
    public const string DisbursementApproved = "DisbursementApproved";
    public const string DisbursementRejected = "DisbursementRejected";
    public const string DisbursementPaid = "DisbursementPaid";

    // used by the admin filter dropdown
    public static readonly string[] All =
    [
      RoleChanged, AccountDeactivated, AccountActivated, BeneficiaryEdited,
    SponsorshipApproved, SponsorshipRejected,
    DisbursementApproved, DisbursementRejected, DisbursementPaid
    ];
}

public static class AuditEntities
{
    public const string User = "User";
    public const string Beneficiary = "Beneficiary";
    public const string Sponsorship = "Sponsorship";
    public const string Disbursement = "Disbursement";
}