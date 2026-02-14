using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionRequest
{
	public DateTime? ContributionDate { get; set; }
	public long? CoreCashRefId { get; set; }
	public Guid? GroupContributionPaymentCodeId { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public string ContributionTypeCode { get; set; }
	public DateTime? PaymentDate { get; set; }
    public long? CoreProductId { get; set; }
    public bool IsDraft { get; set; }
    public string ContributionFeeTypeCode { get; set; }
    public List<GroupContributionMemberItemRequest> Members { get; set; } = [];
}

public class GroupContributionMemberItemRequest
{
    public Guid GroupParticipantMemberId { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public decimal? RegistrationFee { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? EmployerNetAmount { get; set; }
}