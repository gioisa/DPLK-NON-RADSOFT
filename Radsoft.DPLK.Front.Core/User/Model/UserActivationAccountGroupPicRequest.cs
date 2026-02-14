using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UserActivationAccountGroupPicRequest : IRequest<StatusResponse>
{
    [Required]
    public long ParticipantGroupId { get; set; }
    [Required]
    public long ParticipantPicId { get; set; }
    [Required]
    public string Status { get; set; }
    [Required]
    public string PicEmail { get; set; }
    [Required]
    public string Password { get; set; }
}
