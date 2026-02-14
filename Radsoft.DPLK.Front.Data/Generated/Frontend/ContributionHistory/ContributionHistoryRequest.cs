using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ContributionHistoryRequest
{
	[Required]
	public string BankInformation { get; set; }
	public decimal? ContributionFee { get; set; }
	[Required]
	public long CoreCashRefId { get; set; }
	[Required]
	public long CoreContributionId { get; set; }
	[Required]
	public long CoreParticipantId { get; set; }
	[Required]
	public long CoreProductId { get; set; }
	[Required]
	public DateOnly Date { get; set; }
	public decimal? EmployerGrossAmount { get; set; }
	public decimal? EmployerNetAmount { get; set; }
	public decimal? GrossAmount { get; set; }
	public string MvContributionFeeType { get; set; }
	public string MvContributionType { get; set; }
	public decimal? NetAmount { get; set; }
	[Required]
	public string ParticipantType { get; set; }
	public decimal? RegistrationFee { get; set; }
	public string Status { get; set; }

}

