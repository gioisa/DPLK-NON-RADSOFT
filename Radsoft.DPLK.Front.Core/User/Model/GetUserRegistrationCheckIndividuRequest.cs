namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserRegistrationCheckIndividuRequest : IRequest<StatusResponse>
{
    public string Email { get; set; }
}
