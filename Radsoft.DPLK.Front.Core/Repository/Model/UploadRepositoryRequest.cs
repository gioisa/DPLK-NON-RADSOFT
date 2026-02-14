using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UploadRepositoryProfile : Profile
{
    public UploadRepositoryProfile()
    {
        CreateMap<UploadRepositoryRequest, RepositoryRequest>().ReverseMap();
    }
}

public class UploadRepositoryRequest : RepositoryRequest, IRequest<ObjectResponse<Guid>>
{
    public Guid? RepositoryId { get; set; }
    [Required]
    public Guid UserAccountId { get; set; }
}
