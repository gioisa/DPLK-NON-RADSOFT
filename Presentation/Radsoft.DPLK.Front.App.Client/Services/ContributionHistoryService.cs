namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class GetContributionHistoryReportRequest
{
    public long Id { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public bool IsPic { get; set; }
    public long? ProductId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
#endregion

#region Response
public class ContributionHistoryResponse
{
    public Guid Id { get; set; }
    public string BankInformation { get; set; }
    public long CoreCashRefId { get; set; }
    public decimal? ContributionFee { get; set; }
    public long CoreContributionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime Date { get; set; }
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? EmployerNetAmount { get; set; }
    public decimal? GrossAmount { get; set; }
    public MasterValueReferenceModel ContributionFeeType { get; set; }
    public MasterValueReferenceModel ContributionType { get; set; }
    public decimal? NetAmount { get; set; }
    public long CoreParticipantId { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public long CoreProductId { get; set; }
    public decimal? RegistrationFee { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IContributionHistoryService
{
    Task<ListResponse<ContributionHistoryResponse>> List(ListRequest request);
    Task<ObjectResponse<FileModel>> ReportPdf(GetContributionHistoryReportRequest request);
}

public class ContributionHistoryService : IContributionHistoryService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ContributionHistoryService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ListResponse<ContributionHistoryResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ContributionHistoryResponse>>(HttpMethod.Post, $"/v1/ContributionHistory/list", request));
    }

    public async Task<ObjectResponse<FileModel>> ReportPdf(GetContributionHistoryReportRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<FileModel>>(HttpMethod.Post, $"/v1/ContributionHistory/report_pdf", request));
    }
}
