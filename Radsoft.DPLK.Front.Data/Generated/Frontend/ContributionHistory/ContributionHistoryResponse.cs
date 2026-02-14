using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ContributionHistoryResponse
{
	public Guid ContributionHistoryId { get; set; }
	public string BankInformation { get; set; }
	public decimal? ContributionFee { get; set; }
	public long CoreCashRefId { get; set; }
	public long CoreContributionId { get; set; }
	public long CoreParticipantId { get; set; }
	public long CoreProductId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly Date { get; set; }
	public decimal? EmployerGrossAmount { get; set; }
	public decimal? EmployerNetAmount { get; set; }
	public decimal? GrossAmount { get; set; }
	public string MvContributionFeeType { get; set; }
	public string MvContributionType { get; set; }
	public decimal? NetAmount { get; set; }
	public string ParticipantType { get; set; }
	public decimal? RegistrationFee { get; set; }
	public string Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

