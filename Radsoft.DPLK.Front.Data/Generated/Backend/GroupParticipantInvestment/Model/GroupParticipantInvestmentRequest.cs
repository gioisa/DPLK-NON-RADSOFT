using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantInvestmentRequest
{
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantInvestmentId { get; set; }
	public decimal? EmployerPremium { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public string MvEmployerPremiumType { get; set; }
	public string MvPremiumPaymentFreq { get; set; }
	public string MvPremiumType { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }

}

