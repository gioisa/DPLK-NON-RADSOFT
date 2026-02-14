using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class GetUserVerificationGroupPicRequest : IRequest<ObjectResponse<GetUserVerificationGroupPicResponse>>
{
    [Required]
    public string PicNip { get; set; }
    [Required]
    public string PicEmail { get; set; }
    [Required]
    public string CompanyEmail { get; set; }
}
