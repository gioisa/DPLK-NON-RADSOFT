namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionMemberResponse : IMapResponse<GroupContributionMemberResponse, Radsoft.DPLK.Front.Data.Model.GroupContributionMember>
{
	public Guid Id { get; set; }
	public decimal? ContributionFeeValue { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public decimal? EmployerGrossAmount { get; set; }
	public decimal? EmployerNetAmount { get; set; }
	public decimal? GrossAmount { get; set; }
	public Guid GroupContributionId { get; set; }
	public Guid GroupParticipantMemberId { get; set; }
	public decimal? NetAmount { get; set; }
	public decimal? RegistrationFee { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }



    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupContributionMember, GroupContributionMemberResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupContributionMemberId))
            .ForMember(d => d.Nip, opt => opt.MapFrom(s => s.GroupParticipantMember.Nip))
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.GroupParticipantMember.Name));
    }
}

