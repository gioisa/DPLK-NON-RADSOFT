namespace Radsoft.DPLK.Front.Core.Model;

public partial class UserRegistrationResponse: IMapResponse<UserRegistrationResponse, Radsoft.DPLK.Front.Data.Model.UserRegistration>
{
	public Guid Id { get; set; }
	public string CompanyName { get; set; }
	public DateTime CreatedAt { get; set; }
	public string Email { get; set; }
	public string FullName { get; set; }
	public ParticipantType ParticipantType { get; set; }
	public string PhoneNumber { get; set; }
	public StatusApproval Status { get; set; }


    public void Mapping(IMappingExpression<Radsoft.DPLK.Front.Data.Model.UserRegistration, UserRegistrationResponse> map)
    {
        //use this for mapping
        map.ForMember(d => d.Id, opt => opt.MapFrom(s => s.UserRegistrationId))
            .ForMember(d => d.ParticipantType, opt => opt.MapFrom(s => SetParticipantType(s.ParticipantType)))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => SetStatus(s.Status)));
    }

    private ParticipantType SetParticipantType(string participantType)
    {
        if (Enum.TryParse(participantType, out ParticipantType result))
            return result;
        return ParticipantType.None;
    }

    private StatusApproval SetStatus(string status)
    {
        if (Enum.TryParse(status, out StatusApproval result))
            return result;
        return StatusApproval.None;
    }
}

