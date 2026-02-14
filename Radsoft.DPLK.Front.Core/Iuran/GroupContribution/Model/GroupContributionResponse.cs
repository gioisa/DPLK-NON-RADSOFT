namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionResponse : IMapResponse<GroupContributionResponse, Radsoft.DPLK.Front.Data.Model.GroupContribution>
{
	public Guid Id { get; set; }
	public DateTime? ContributionDate { get; set; }
	public long? CoreCashRefId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid? GroupContributionPaymentCodeId { get; set; }
	public Guid GroupParticipantId { get; set; }
	public MasterValueReferenceModel ContributionType { get; set; }
    public MasterValueReferenceModel ContributionFeeType { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string PaymentCode { get; set; }
    public long? CoreProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public decimal? TotalContributionFeeValue { get; set; }
    public decimal? TotalEmployerGrossAmount { get; set; }
    public decimal? TotalGrossAmount { get; set; }
    public decimal? TotalEmployerNetAmount { get; set; }
    public decimal? TotalNetAmount { get; set; }
    public decimal? TotalRegistrationFee { get; set; }
    public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupContribution, GroupContributionResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupContributionId))
            .ForMember(d => d.ContributionDate, opt => opt.MapFrom(s => s.ContributionDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.PaymentDate, opt => opt.MapFrom(s => s.PaymentDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.PaymentCode, opt => opt.MapFrom(s => s.GroupContributionPaymentCode.PaymentCode))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

