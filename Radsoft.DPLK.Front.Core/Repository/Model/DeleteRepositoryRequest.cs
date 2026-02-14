using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class DeleteRepositoryOuterRequest
{
    [Required]
    public Guid Id { get; set; }
}

public class DeleteRepositoryRequest : DeleteRepositoryOuterRequest, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
