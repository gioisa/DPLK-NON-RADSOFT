namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantMemberBeneficiaryResponse : IMapResponse<GroupParticipantMemberBeneficiaryResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary>
{
	public Guid Id { get; set; }
	public long? CoreGroupParticipantMemberBeneficiaryId { get; set; }
	public long? CoreGroupParticipantMemberId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? DateOfBirth { get; set; }
	public Guid GroupParticipantMemberId { get; set; }
	public string IdNumber { get; set; }
	public bool? IsDeleted { get; set; }
    public string MvBeneficiaryRelation { get; set; }
    public MasterValueReferenceModel BeneficiaryRelation { get; set; }
	public string Name { get; set; }
	public string PlaceOfBirth { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantMemberBeneficiary, GroupParticipantMemberBeneficiaryResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupParticipantMemberBeneficiaryId));
    }
}

