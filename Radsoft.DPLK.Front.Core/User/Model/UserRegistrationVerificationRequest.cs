namespace Radsoft.DPLK.Front.Core.Model;

public class UserRegistrationVerificationOuterRequest
{
    public Guid UserRegistrationId { get; set; }
    public bool IsVerified { get; set; }
}

public class UserRegistrationVerificationRequest : UserRegistrationVerificationOuterRequest, IRequest<StatusResponse>
{
    public Guid UserAccountId { get; set; }
}
