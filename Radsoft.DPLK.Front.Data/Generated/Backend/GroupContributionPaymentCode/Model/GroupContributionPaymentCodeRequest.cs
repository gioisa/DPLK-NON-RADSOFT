using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionPaymentCodeRequest
{
	public DateOnly? EndDate { get; set; }
	[Required]
	public Guid GroupParticipantId { get; set; }
	public string PaymentCode { get; set; }
	public DateOnly? StartDate { get; set; }
	public string Status { get; set; }
	public decimal? TotalGrossAmount { get; set; }

}

