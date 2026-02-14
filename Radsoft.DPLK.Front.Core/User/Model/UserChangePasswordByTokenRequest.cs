namespace Radsoft.DPLK.Front.Core.Model;

public class UserChangePasswordByTokenRequest : IRequest<StatusResponse>
{
    public Guid Token { get; set; }
    public string NewPassword { get; set; }
}
