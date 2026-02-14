using Radsoft.DPLK.Front.Core.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class SaveConfigSettingProfile : Profile
{
    public SaveConfigSettingProfile()
    {
        CreateMap<SaveConfigSettingRequest, SettingConfig>().ReverseMap();
    }
}

public class SaveConfigSettingRequest : SettingConfig, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
