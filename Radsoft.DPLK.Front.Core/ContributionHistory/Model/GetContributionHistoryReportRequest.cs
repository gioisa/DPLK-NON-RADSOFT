namespace Radsoft.DPLK.Front.Core.Model;

public class GetContributionHistoryReportRequest : IRequest<ObjectResponse<FileModel>>
{
    public long Id { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
    public long? ProductId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
