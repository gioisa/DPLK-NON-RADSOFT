using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UserActivationAccountGroupMemberRequest : IRequest<StatusResponse>
{
    [Required]
    public long ParticipantGroupId { get; set; }
    [Required]
    public long ParticipantMemberId { get; set; }
    [Required]
    public string Status { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
}
