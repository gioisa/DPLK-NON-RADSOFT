using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UserActivationAccountIndividuRequest : IRequest<StatusResponse>
{
    [Required]
    public long ParticipantId { get; set; }
    [Required]
    public string Status { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
}
