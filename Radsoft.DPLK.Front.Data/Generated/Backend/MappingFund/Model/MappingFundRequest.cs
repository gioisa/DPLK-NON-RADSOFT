using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundRequest
{
	public long? CoreParticipantId { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public string MvRiskAppetite { get; set; }
	public string ParticipantType { get; set; }

}

