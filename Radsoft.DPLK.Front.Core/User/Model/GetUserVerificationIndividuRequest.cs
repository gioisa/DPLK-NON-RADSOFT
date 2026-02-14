using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserVerificationIndividuRequest : IRequest<ObjectResponse<GetUserVerificationIndividuResponse>>
{
    [Required]
    public string Email { get; set; }
    [Required]
    public string IdCardNumber { get; set; }
    [Required]
    public DateTime DateOfBirth { get; set; }
}
