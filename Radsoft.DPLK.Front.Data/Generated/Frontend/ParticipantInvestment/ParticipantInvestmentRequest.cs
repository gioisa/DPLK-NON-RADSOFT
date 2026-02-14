using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantInvestmentRequest
{
	public long? CoreParticipantId { get; set; }
	public long? CoreParticipantInvestmentId { get; set; }
	public string InvestmentPurposeOther { get; set; }
	public string MvGrossIncome { get; set; }
	public string MvInvestmentPurpose { get; set; }
	public string MvPremiumPaymentFreq { get; set; }
	public string MvSourceOfFund { get; set; }
	[Required]
	public Guid ParticipantId { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }
	public string SourceOfFundOther { get; set; }

}

