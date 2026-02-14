namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantInvestmentResponse : IMapResponse<ParticipantInvestmentResponse, Radsoft.DPLK.Front.Data.Model.ParticipantInvestment>
{
	public Guid Id { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid ParticipantId { get; set; }
	public string InvestmentPurposeOther { get; set; }
	public MasterValueReferenceModel GrossIncome { get; set; }
	public MasterValueReferenceModel InvestmentPurpose { get; set; }
	public MasterValueReferenceModel PremiumPaymentFreq { get; set; }
	public MasterValueReferenceModel SourceOfFund { get; set; }
	public long? CoreParticipantId { get; set; }
	public long? CoreParticipantInvestmentId { get; set; }
	public int? PensionAge { get; set; }
	public decimal? Premium { get; set; }
	public string SourceOfFundOther { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantInvestment, ParticipantInvestmentResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ParticipantInvestmentId));
    }
}

