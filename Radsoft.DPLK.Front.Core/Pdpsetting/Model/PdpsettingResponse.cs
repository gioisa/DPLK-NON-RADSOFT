namespace Radsoft.DPLK.Front.Core.Model;

public partial class PdpsettingResponse : IMapResponse<PdpsettingResponse, Radsoft.DPLK.Front.Data.Model.Pdpsetting>
{
	public Guid Id { get; set; }
	public long? CoreOrganizationId { get; set; }
	public long? CorePdpsettingId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public DateOnly? EffectiveDate { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Pdpsetting, PdpsettingResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.PdpsettingId))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

