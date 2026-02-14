namespace Radsoft.DPLK.Front.Core.Model;

public partial class ParticipantChangeRequestResponse : IMapResponse<ParticipantChangeRequestResponse, Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest>
{
	public Guid Id { get; set; }
	public long CoreParticipantId { get; set; }
	public DateTime CreatedAt { get; set; }
	public string CreatedBy { get; set; }
	public Guid ParticipantId { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public StatusApproval Status { get; set; }
	public DateTime? UpdatedAt { get; set; }
	public string UpdatedBy { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.ParticipantChangeRequest, ParticipantChangeRequestResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.ParticipantChangeRequestId))
            .ForMember(d => d.ParticipantType, opt => opt.MapFrom(s => SetParticipantType(s.ParticipantType)))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private ParticipantType SetParticipantType(string participantType)
    {
        if (Enum.TryParse(participantType, true, out ParticipantType result))
            return result;
        return ParticipantType.None;
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, true, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}
