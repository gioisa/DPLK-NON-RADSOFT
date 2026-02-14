using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantInvestmentRequest
{
	public string InvestmentPurposeOther { get; set; }
	public string GrossIncomeCode { get; set; }
	public string InvestmentPurposeCode { get; set; }
	public string PremiumPaymentFreqCode { get; set; }
	public string SourceOfFundCode { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }
	public string SourceOfFundOther { get; set; }
    public Guid ParticipantId { get; set; }
}
