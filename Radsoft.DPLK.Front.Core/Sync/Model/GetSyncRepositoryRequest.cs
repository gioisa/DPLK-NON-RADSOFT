using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncRepositoryRequest : IRequest<ListResponse<GetSyncRepositoryResponse>>
{
    public List<string> Moduls { get; set; }
    public long ParticipantId { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
}
