namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class CashRefResponse
{
    public Guid Id { get; set; }
    public string BankAccountName { get; set; }
    public string BankAccountNumber { get; set; }
    public long? CoreBankBranchId { get; set; }
    public string BankBranchName { get; set; }
    public long? CoreBankId { get; set; }
    public string BankName { get; set; }
    public long CoreCashRefId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public MasterValueReferenceModel Currency { get; set; }
    public string Name { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface ICashRefService
{
    Task<ObjectResponse<CashRefResponse>> Get(long coreId);
    Task<ListResponse<CashRefResponse>> List(ListRequest request);
}

public class CashRefService : ICashRefService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public CashRefService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<CashRefResponse>> Get(long coreId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<CashRefResponse>>(HttpMethod.Get, $"/v1/CashRef/get_by_core_id/{coreId}", null));
    }

    public async Task<ListResponse<CashRefResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<CashRefResponse>>(HttpMethod.Post, $"/v1/CashRef/list", request));
    }
}
