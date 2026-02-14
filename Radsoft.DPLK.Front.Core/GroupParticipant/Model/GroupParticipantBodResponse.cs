namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantBodResponse : IMapResponse<GroupParticipantBodResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantBod>
{
	public Guid Id { get; set; }
	public long? CoreGroupParticipantBodId { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid GroupParticipantId { get; set; }
	public bool? IsDeleted { get; set; }
	public MasterValueReferenceModel Citizenship { get; set; }
	public string Name { get; set; }
	public string Title { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantBod, GroupParticipantBodResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupParticipantBodId));
    }
}

