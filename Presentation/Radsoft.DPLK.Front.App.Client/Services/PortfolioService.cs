namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class GetPortfolioInformasiRekeningRequest
{
    public long Id { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
    public long? CoreProductId { get; set; }
    public DateTime Date { get; set; }
}

public class GetPortfolioInformasiFundInvestmentRequest
{
    public long Id { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
    public long? CoreProductId { get; set; }
    public DateTime Date { get; set; }
}

public class GetPortfolioReportRequest
{
    public long Id { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
    public long? ProductId { get; set; }
    public DateTime Date { get; set; }
}
#endregion

#region Response
public class GetPortfolioInformasiRekeningResponse
{
    public MasterValueReferenceModel ContributionType { get; set; }
    public decimal NetAmount { get; set; }
    public decimal EmployerNetAmount { get; set; }
    public decimal Total { get; set; }
    public decimal KepemilikanPersen { get; set; }
}

public class GetPortfolioInformasiFundInvestmentResponse
{
    public DateOnly Date { get; set; }
    public string Fund { get; set; }
    public MasterValueReferenceModel FundType { get; set; }
    public MasterValueReferenceModel Currency { get; set; }
    public MasterValueReferenceModel RiskAppetie { get; set; }
    public decimal MarketValue { get; set; }
    public decimal EmployerMarketValue { get; set; }
    public decimal TotalMarketValue { get; set; }
    public decimal KepemilikanPersen { get; set; }
    public decimal Amount { get; set; }
    public decimal EmployerAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Unit { get; set; }
    public decimal EmployerUnit { get; set; }
    public decimal TotalUnit { get; set; }
    public decimal Unrealized { get; set; }
    public decimal EmployerUnrealized { get; set; }
    public decimal TotalUnrealized { get; set; }
}
#endregion

public interface IPortfolioService
{
    Task<ListResponse<GetPortfolioInformasiRekeningResponse>> GetPortfolioInformasiRekening(GetPortfolioInformasiRekeningRequest request);
    Task<ListResponse<GetPortfolioInformasiFundInvestmentResponse>> GetPortfolioInformasiFundInvestment(GetPortfolioInformasiFundInvestmentRequest request);
    Task<ObjectResponse<FileModel>> ReportPdf(GetPortfolioReportRequest request);
}

public class PortfolioService : IPortfolioService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;
    public PortfolioService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ListResponse<GetPortfolioInformasiRekeningResponse>> GetPortfolioInformasiRekening(GetPortfolioInformasiRekeningRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GetPortfolioInformasiRekeningResponse>>(HttpMethod.Post, $"/v1/Portfolio/get_informasi_rekening", request));
    }

    public async Task<ListResponse<GetPortfolioInformasiFundInvestmentResponse>> GetPortfolioInformasiFundInvestment(GetPortfolioInformasiFundInvestmentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GetPortfolioInformasiFundInvestmentResponse>>(HttpMethod.Post, $"/v1/Portfolio/get_informasi_fund_investment", request));
    }

    public async Task<ObjectResponse<FileModel>> ReportPdf(GetPortfolioReportRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<FileModel>>(HttpMethod.Post, $"/v1/Portfolio/report_pdf", request));
    }
}
