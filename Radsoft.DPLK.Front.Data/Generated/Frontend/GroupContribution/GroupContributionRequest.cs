using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupContributionRequest
{
	public DateOnly? ContributionDate { get; set; }
	public long? CoreCashRefId { get; set; }
	public long? CoreGroupContributionGeneratedId { get; set; }
	public long? CoreProductId { get; set; }
	public Guid? GroupContributionPaymentCodeId { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public string MvContributionFeeType { get; set; }
	public string MvContributionType { get; set; }
	public DateOnly? PaymentDate { get; set; }
	public string Status { get; set; }
	public decimal? TotalContributionFeeValue { get; set; }
	public decimal? TotalEmployerGrossAmount { get; set; }
	public decimal? TotalEmployerNetAmount { get; set; }
	public decimal? TotalGrossAmount { get; set; }
	public decimal? TotalNetAmount { get; set; }
	public decimal? TotalRegistrationFee { get; set; }

}

