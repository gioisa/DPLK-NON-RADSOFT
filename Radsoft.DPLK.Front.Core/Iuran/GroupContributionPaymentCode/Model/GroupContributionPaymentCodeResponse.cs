namespace Radsoft.DPLK.Front.Core.Model;

public partial class GroupContributionPaymentCodeResponse : IMapResponse<GroupContributionPaymentCodeResponse, Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode>
{
	public Guid Id { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid GroupParticipantId { get; set; }
	public DateTime? EndDate { get; set; }
	public string PaymentCode { get; set; }
	public DateTime? StartDate { get; set; }
	public StatusApproval Status { get; set; }
	public decimal? TotalGrossAmount { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.GroupContributionPaymentCode, GroupContributionPaymentCodeResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.GroupContributionPaymentCodeId))
            .ForMember(d => d.StartDate, opt => opt.MapFrom(s => s.StartDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.EndDate, opt => opt.MapFrom(s => s.EndDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

