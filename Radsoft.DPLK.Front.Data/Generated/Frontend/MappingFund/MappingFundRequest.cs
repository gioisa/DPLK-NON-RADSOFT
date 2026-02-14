using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

public class MappingFundRequest
{
	public long? CoreParticipantId { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public string MvRiskAppetite { get; set; }
	public string ParticipantType { get; set; }

}

