using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserVerificationGroupMemberRequest : IRequest<ObjectResponse<GetUserVerificationGroupMemberResponse>>
{
    [Required]
    public string Nip { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public DateTime DateOfBirth { get; set; }
}
