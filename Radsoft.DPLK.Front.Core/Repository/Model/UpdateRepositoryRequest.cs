using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class UpdateRepositoryOuterRequest
{
    public List<string> Moduls { get; set; }
    public Guid ParticipantId { get; set; }
    public long CoreParticipantId { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
}

public class UpdateRepositoryRequest : UpdateRepositoryOuterRequest, IRequest<StatusResponse>
{
    [Required]
    public Guid UserAccountId { get; set; }
}
