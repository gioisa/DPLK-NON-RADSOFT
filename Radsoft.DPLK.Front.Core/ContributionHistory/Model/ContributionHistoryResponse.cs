namespace Radsoft.DPLK.Front.Core.Model;

public partial class ContributionHistoryResponse : IMapResponse<ContributionHistoryResponse, Radsoft.DPLK.Front.Data.Model.ContributionHistory>
{
	public Guid Id { get; set; }
	public string BankInformation { get; set; }
	public long CoreCashRefId { get; set; }
	public decimal? ContributionFee { get; set; }
	public long CoreContributionId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime Date { get; set; }
	public decimal? EmployerGrossAmount { get; set; }
	public decimal? EmployerNetAmount { get; set; }
	public decimal? GrossAmount { get; set; }
	public MasterValueReferenceModel ContributionFeeType { get; set; }
	public MasterValueReferenceModel ContributionType { get; set; }
	public decimal? NetAmount { get; set; }
	public long CoreParticipantId { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public long CoreProductId { get; set; }
	public decimal? RegistrationFee { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ContributionHistory, ContributionHistoryResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ContributionHistoryId))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)))
            .ForMember(d => d.ParticipantType, opt => opt.MapFrom(s => SetType(s.ParticipantType)))
            .ForMember(d => d.Date, opt => opt.MapFrom(s => s.Date.ToDateTime(TimeOnly.MinValue)));
    }

    private ParticipantType SetType(string type)
    {
        if (Enum.TryParse(type, out ParticipantType value))
            return value;
        return ParticipantType.None;
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, out StatusApproval value))
            return value;
        return StatusApproval.None;
    }
}

