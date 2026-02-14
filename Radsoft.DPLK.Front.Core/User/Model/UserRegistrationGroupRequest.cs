using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UserRegistrationGroupRequest : IRequest<StatusResponse>
{
    [Required]
    public string Email { get; set; }
    [Required]
    public string CompanyName { get; set; }
    [Required]
    public string PicName { get; set; }
    [Required]
    public string PicPhoneNumber { get; set; }
}
