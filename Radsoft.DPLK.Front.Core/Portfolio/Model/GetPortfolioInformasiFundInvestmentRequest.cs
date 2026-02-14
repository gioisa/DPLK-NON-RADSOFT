namespace Radsoft.DPLK.Front.Core.Model;

public class GetPortfolioInformasiFundInvestmentRequest : IRequest<ListResponse<GetPortfolioInformasiFundInvestmentResponse>>
{
    public long Id { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
    public long? CoreProductId { get; set; }
    public DateTime Date { get; set; }
}
