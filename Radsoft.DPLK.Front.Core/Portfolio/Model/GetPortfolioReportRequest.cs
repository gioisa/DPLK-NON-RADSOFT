namespace Radsoft.DPLK.Front.Core.Model;

public class GetPortfolioReportRequest : IRequest<ObjectResponse<FileModel>>
{
    public long Id { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
    public long? ProductId { get; set; }
    public DateTime Date { get; set; }
}
