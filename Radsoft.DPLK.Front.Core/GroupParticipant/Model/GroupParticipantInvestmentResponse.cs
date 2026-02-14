namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupParticipantInvestmentResponse : IMapResponse<GroupParticipantInvestmentResponse, Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment>
{
	public Guid Id { get; set; }
	public long? CoreGroupParticipantId { get; set; }
	public long? CoreGroupParticipantInvestmentId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public decimal? EmployerPremium { get; set; }
	public Guid GroupParticipantId { get; set; }
	public MasterValueReferenceModel EmployerPremiumType { get; set; }
	public MasterValueReferenceModel PremiumPaymentFreq { get; set; }
	public MasterValueReferenceModel PremiumType { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupParticipantInvestment, GroupParticipantInvestmentResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupParticipantInvestmentId));
    }
}

