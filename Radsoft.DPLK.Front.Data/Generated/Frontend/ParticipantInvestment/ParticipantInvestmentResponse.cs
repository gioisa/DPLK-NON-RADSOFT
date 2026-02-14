using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class ParticipantInvestmentResponse
{
	public Guid ParticipantInvestmentId { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreParticipantInvestmentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string InvestmentPurposeOther { get; set; }
	public string MvGrossIncome { get; set; }
	public string MvInvestmentPurpose { get; set; }
	public string MvPremiumPaymentFreq { get; set; }
	public string MvSourceOfFund { get; set; }
	public Guid ParticipantId { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }
	public string SourceOfFundOther { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

