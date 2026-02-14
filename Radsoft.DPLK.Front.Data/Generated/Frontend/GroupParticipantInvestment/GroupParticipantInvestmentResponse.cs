using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupParticipantInvestmentResponse
{
	public Guid GroupParticipantInvestmentId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantInvestmentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public decimal? EmployerPremium { get; set; }
	public Guid GroupParticipantId { get; set; }
	public string MvEmployerPremiumType { get; set; }
	public string MvPremiumPaymentFreq { get; set; }
	public string MvPremiumType { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

