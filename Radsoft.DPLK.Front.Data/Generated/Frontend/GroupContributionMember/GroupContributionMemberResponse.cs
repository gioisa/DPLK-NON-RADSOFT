using System;
using System.Linq;
using System.Text;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupContributionMemberResponse
{
	public Guid GroupContributionMemberId { get; set; }
	public decimal? ContributionFeeValue { get; set; }
	public long? CoreGroupContributionMemberGeneratedId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public decimal? EmployerGrossAmount { get; set; }
	public decimal? EmployerNetAmount { get; set; }
	public decimal? GrossAmount { get; set; }
	public Guid GroupContributionId { get; set; }
	public Guid GroupParticipantMemberId { get; set; }
	public decimal? NetAmount { get; set; }
	public decimal? RegistrationFee { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }

}

