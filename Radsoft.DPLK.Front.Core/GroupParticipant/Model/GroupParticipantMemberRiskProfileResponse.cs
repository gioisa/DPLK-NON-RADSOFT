namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantMemberRiskProfileResponse : IMapResponse<GroupParticipantMemberRiskProfileResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfile>
{
	public Guid Id { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
	public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime Date { get; set; }
	public Guid GroupParticipantMemberId { get; set; }
	public string ProfileName { get; set; }
	public int? TotalScore { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
    public List<GroupParticipantMemberRiskProfileAnswerResponse> Answers { get; set; } = [];


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberRiskProfile, GroupParticipantMemberRiskProfileResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupParticipantMemberRiskProfileId))
            .ForMember(d => d.Answers, opt => opt.MapFrom(s => s.GroupParticipantMemberRiskProfileAnswer))
            .ForMember(d => d.Date, opt => opt.MapFrom(s => s.Date.ToDateTime(TimeOnly.MinValue)));
    }
}

