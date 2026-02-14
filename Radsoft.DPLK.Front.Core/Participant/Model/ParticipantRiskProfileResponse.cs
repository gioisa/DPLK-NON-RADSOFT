namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantRiskProfileResponse : IMapResponse<ParticipantRiskProfileResponse, Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile>
{
	public Guid Id { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid ParticipantId { get; set; }
	public DateTime Date { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreParticipantRiskProfileId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
    public List<ParticipantRiskProfileAnswerResponse> Answers { get; set; } = [];


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantRiskProfile, ParticipantRiskProfileResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ParticipantRiskProfileId))
            .ForMember(d => d.Answers, opt => opt.MapFrom(s => s.ParticipantRiskProfileAnswer))
            .ForMember(d => d.Date, opt => opt.MapFrom(s => s.Date.ToDateTime(TimeOnly.MinValue)));
    }
}

