using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class GroupContributionMemberRequest
{
	public decimal? ContributionFeeValue { get; set; }
	public long? CoreGroupContributionMemberGeneratedId { get; set; }
	public decimal? EmployerGrossAmount { get; set; }
	public decimal? EmployerNetAmount { get; set; }
	public decimal? GrossAmount { get; set; }
	[Required]
	public Guid GroupContributionId { get; set; }
	[Required]
	public Guid GroupParticipantMemberId { get; set; }
	public decimal? NetAmount { get; set; }
	public decimal? RegistrationFee { get; set; }

}

