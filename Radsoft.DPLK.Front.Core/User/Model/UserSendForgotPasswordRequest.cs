using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UserSendForgotPasswordRequest : IRequest<StatusResponse>
{
    [Required]
    public string Email { get; set; }
}
