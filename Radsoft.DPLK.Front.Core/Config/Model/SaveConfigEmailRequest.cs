using Radsoft.DPLK.Front.Core.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class SaveConfigEmailProfile : Profile
{
    public SaveConfigEmailProfile()
    {
        CreateMap<SaveConfigEmailRequest, EmailConfig>().ReverseMap();
    }
}

public class SaveConfigEmailRequest : EmailConfig, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
