using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class DownloadRepositoryRequest : IRequest<ObjectResponse<FileByteModel>>
{
    [Required]
    public Guid Id { get; set; }
}
