namespace Radsoft.DPLK.Front.Core.Model;

public class UserChangePasswordOuterRequest
{
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
}

public class UserChangePasswordRequest : UserChangePasswordOuterRequest, IRequest<StatusResponse>
{
    public Guid UserAccountId { get; set; }
}
