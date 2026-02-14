using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UserRegistrationIndividuRequest : IRequest<StatusResponse>
{
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
}
