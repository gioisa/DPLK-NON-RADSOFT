using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantRiskProfileRequest
{
    public Guid ParticipantId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }
    public List<ParticipantRiskProfileAnswerRequest> Answer { get; set; } = [];
}

