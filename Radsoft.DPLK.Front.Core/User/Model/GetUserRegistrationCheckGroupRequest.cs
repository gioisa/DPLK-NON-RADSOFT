namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserRegistrationCheckGroupRequest : IRequest<StatusResponse>
{
    public string Email { get; set; }
}
