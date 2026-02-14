namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncContributionIndividuResponse
{
    public long ContributionId { get; set; }
    public DateOnly Date { get; set; }
    public long ParticipantId { get; set; }
    public long ProductId { get; set; }
    public string MvContributionType { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal RegistrationFee { get; set; }
    public string MvContributionFeeType { get; set; }
    public decimal ContributionFeeValue { get; set; }
    public decimal NetAmount { get; set; }
    public long CashRefId { get; set; }
    public string BankInformation { get; set; }
    public string Status { get; set; }
}

public class GetSyncContributionGroupResponse
{
    public long GroupContributionMemberId { get; set; }
    public DateOnly Date { get; set; }
    public long GroupParticipantMemberId { get; set; }
    public long ProductId { get; set; }
    public string MvContributionType { get; set; }
    public decimal EmployerGrossAmount { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal RegistrationFee { get; set; }
    public string MvContributionFeeType { get; set; }
    public decimal ContributionFeeValue { get; set; }
    public decimal EmployerNetAmount { get; set; }
    public decimal NetAmount { get; set; }
    public long CashRefId { get; set; }
    public string BankInformation { get; set; }
    public string Status { get; set; }
}
