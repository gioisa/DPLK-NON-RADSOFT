namespace Radsoft.DPLK.Front.Core.Model;

public partial class FundPositionResponse : IMapResponse<FundPositionResponse, Radsoft.DPLK.Front.Data.Model.FundPosition>
{
	public Guid Id { get; set; }
	public decimal? Amount { get; set; }
	public decimal? AvgPrice { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateTime? Date { get; set; }
	public decimal? EmployerAmount { get; set; }
	public decimal? EmployerMarketValue { get; set; }
	public decimal? EmployerUnit { get; set; }
	public decimal? EmployerUnrealized { get; set; }
	public long? CoreEndDayTrailsId { get; set; }
	public long? CoreFundId { get; set; }
    public string FundName { get; set; }
    public string FundCurrency { get; set; }
    public long CoreFundPositionId { get; set; }
	public decimal? MarketValue { get; set; }
	public decimal? Nav { get; set; }
	public long? CoreParticipantId { get; set; }
    public string ParticipantName { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public long? CoreProductId { get; set; }
	public StatusApproval Status { get; set; }
	public decimal? Unit { get; set; }
	public decimal? Unrealized { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
    public SourceOfFundType SourceOfFundType { get; set; }

    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.FundPosition, FundPositionResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.FundPositionId))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)))
            .ForMember(d => d.ParticipantType, opt => opt.MapFrom(s => SetType(s.ParticipantType)))
            .ForMember(d => d.SourceOfFundType, opt => opt.MapFrom(s => SetSourceOfFundType(s.SourceOfFundType)))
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

    private SourceOfFundType SetSourceOfFundType(string sourceOfFundType)
    {
        if (Enum.TryParse(sourceOfFundType, true, out SourceOfFundType value))
            return value;
        return SourceOfFundType.None;
    }
}

