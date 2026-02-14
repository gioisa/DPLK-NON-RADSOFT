namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantRiskProfileAnswerResponse : IMapResponse<ParticipantRiskProfileAnswerResponse, Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer>
{
	public Guid Id { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid ParticipantRiskProfileId { get; set; }
	public long? CoreParticipantRiskProfileAnswerId { get; set; }
	public long? CoreParticipantRiskProfileId { get; set; }
	public long? CoreRiskProfileAnswerId { get; set; }
	public string RiskProfileAnwserText { get; set; }
	public long? CoreRiskProfileQuestionId { get; set; }
	public string RiskProfileQuestionText { get; set; }
	public int? Score { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfileAnswer, ParticipantRiskProfileAnswerResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ParticipantRiskProfileAnswerId));
    }
}

