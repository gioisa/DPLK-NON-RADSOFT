namespace Radsoft.DPLK.Front.Core.Model;

public partial class ActuarialResponse : IMapResponse<ActuarialResponse, Radsoft.DPLK.Front.Data.Model.Actuarial>
{
	public Guid Id { get; set; }
	public long CoreActuarialId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public int? Month { get; set; }
	public MasterValueReferenceModel ActuarialParticipantType { get; set; }
	public MasterValueReferenceModel ActuarialType { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }
	public decimal? Value { get; set; }
	public int? Year { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.Actuarial, ActuarialResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ActuarialId))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval value))
            return value;
        return StatusApproval.None;
    }
}

