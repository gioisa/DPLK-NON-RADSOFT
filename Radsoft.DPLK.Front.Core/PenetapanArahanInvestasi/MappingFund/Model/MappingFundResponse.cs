namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundResponse : IMapResponse<MappingFundResponse, Radsoft.DPLK.Front.Data.Model.MappingFund>
{
	public Guid Id { get; set; }
	public long? CoreParticipantId { get; set; }
    public string ParticipantName { get; set; }
    public string ParticipantNumber { get; set; }
    public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? EffectiveDate { get; set; }
	public MasterValueReferenceModel RiskAppetite { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public List<MappingFundItemResponse> FundItems { get; set; }
	public List<MappingFundMemberResponse> FundMembers { get; set; }
    public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.MappingFund, MappingFundResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.MappingFundId))
            .ForMember(d => d.ParticipantType, opt => opt.MapFrom(s => SetParticipantType(s.ParticipantType)))
            .ForMember(d => d.EffectiveDate, opt => opt.MapFrom(s => s.EffectiveDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.FundItems, opt => opt.MapFrom(s => s.MappingFundItem))
            .ForMember(d => d.FundMembers, opt => opt.MapFrom(s => s.MappingFundMember));
    }

    private ParticipantType SetParticipantType(string participantType)
    {
        if (Enum.TryParse(participantType, true, out ParticipantType result))
            return result;
        return ParticipantType.None;
    }
}

