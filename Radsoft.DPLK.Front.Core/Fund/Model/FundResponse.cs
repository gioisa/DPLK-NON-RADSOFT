namespace Radsoft.DPLK.Front.Core.Model;

public partial class FundResponse : IMapResponse<FundResponse, Radsoft.DPLK.Front.Data.Model.Fund>
{
	public Guid Id { get; set; }
	public long CoreFundId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public string Description { get; set; }
	public DateTime? DueDate { get; set; }
	public MasterValueReferenceModel Currency { get; set; }
	public MasterValueReferenceModel FundType { get; set; }
	public MasterValueReferenceModel RiskAppetite { get; set; }
	public string Name { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Fund, FundResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.FundId))
            .ForMember(d => d.DueDate, opt => opt.MapFrom(s => s.DueDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

