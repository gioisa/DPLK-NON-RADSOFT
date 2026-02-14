namespace Radsoft.DPLK.Front.Core.Model;

public partial class MappingFundMemberResponse : IMapResponse<MappingFundMemberResponse, Radsoft.DPLK.Front.Data.Model.MappingFundMember>
{
	public Guid Id { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
    public string GroupParticipantMemberName { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? EffectiveDate { get; set; }
	public Guid MappingFundId { get; set; }
	public StatusApproval Status { get; set; }
    public List<MappingFundMemberItemResponse> MemberFundItems { get; set; }
    public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.MappingFundMember, MappingFundMemberResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.MappingFundMemberId))
            .ForMember(d => d.EffectiveDate, opt => opt.MapFrom(s => s.EffectiveDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)))
            .ForMember(d => d.MemberFundItems, opt => opt.MapFrom(s => s.MappingFundMemberItem));   
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

