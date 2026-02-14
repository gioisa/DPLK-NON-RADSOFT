using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class GetRepositoryByIdRequest : IRequest<ObjectResponse<FileModel>>
{
    [Required]
    public Guid Id { get; set; }
}

public class GetRepositoryByteByIdRequest : IRequest<ObjectResponse<FileByteModel>>
{
    [Required]
    public Guid Id { get; set; }
}
