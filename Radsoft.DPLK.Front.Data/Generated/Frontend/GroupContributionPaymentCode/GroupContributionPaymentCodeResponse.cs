using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupContributionPaymentCodeResponse
{
	public Guid GroupContributionPaymentCodeId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly? EndDate { get; set; }
	public Guid GroupParticipantId { get; set; }
	public string PaymentCode { get; set; }
	public DateOnly? StartDate { get; set; }
	public string Status { get; set; }
	public decimal? TotalGrossAmount { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

