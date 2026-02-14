using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionPaymentCodeRequest
{
	[Required]
	public Guid GroupParticipantId { get; set; }
	public DateTime? EndDate { get; set; }
	public DateTime? StartDate { get; set; }
	public decimal? TotalGrossAmount { get; set; }
    public bool IsDraft { get; set; }

}

