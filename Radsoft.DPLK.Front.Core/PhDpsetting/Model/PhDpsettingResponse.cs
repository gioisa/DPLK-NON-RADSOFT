namespace Radsoft.DPLK.Front.Core.Model;

public partial class PhDpsettingResponse : IMapResponse<PhDpsettingResponse, Radsoft.DPLK.Front.Data.Model.PhDpsetting>
{
	public Guid Id { get; set; }
	public decimal? BasicSalary { get; set; }
	public long? CoreOrganizationId { get; set; }
	public long? CorePhDpsettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public MasterValueReferenceModel Grade { get; set; }
	public MasterValueReferenceModel Position { get; set; }
	public decimal? Phdp { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.PhDpsetting, PhDpsettingResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.PhDpsettingId))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

