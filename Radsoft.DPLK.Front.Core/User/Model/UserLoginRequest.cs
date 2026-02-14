using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UserLoginRequest : IRequest<ObjectResponse<LoggedUserModel>>
{
    [Required]
    public string Username { get; set; }
    [Required]
    public string Password { get; set; }
}
