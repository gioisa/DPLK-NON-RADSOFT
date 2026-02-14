namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class BankResponse
{
    public long CoreBankId { get; set; }
    public string Name { get; set; }

    public BankResponse()
    {

    }

    public BankResponse(long coreBankId, string name)
    {
        CoreBankId = coreBankId;
        Name = name;
    }
}

public class BankBranchResponse
{
    public long CoreBankBranchId { get; set; }
    public long CoreBankId { get; set; }
    public string Name { get; set; }

    public BankBranchResponse()
    {

    }

    public BankBranchResponse(long coreBankBranchId, long coreBankId, string name)
    {
        CoreBankBranchId = coreBankBranchId;
        CoreBankId = coreBankId;
        Name = name;
    }
}
#endregion

public interface IBankService
{
    Task<ListResponse<BankResponse>> List(long? coreBankId = null, string search = null, int? start = null, int? length = null);
    Task<ListResponse<BankBranchResponse>> ListBranch(long coreBankId, long? coreBankBranchId = null, string search = null, int? start = null, int? length = null);
}

public class BankService : IBankService
{
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public BankService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }

    public async Task<ListResponse<BankResponse>> List(long? coreBankId = null, string search = null, int? start = null, int? length = null)
    {
        string param = string.Empty;
        if (coreBankId.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}coreBankId={coreBankId.Value}";

        if (!string.IsNullOrEmpty(search))
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}search={search}";

        if (start.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}start={start.Value}";

        if (length.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}length={length.Value}";

        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<BankResponse>>(HttpMethod.Get, $"/v1/Bank/list{(string.IsNullOrEmpty(param) ? string.Empty : $"?{param}")}", null));
    }

    public async Task<ListResponse<BankBranchResponse>> ListBranch(long coreBankId, long? coreBankBranchId = null, string search = null, int? start = null, int? length = null)
    {
        string param = string.Empty;
        if (coreBankBranchId.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}coreBankBranchId={coreBankBranchId.Value}";

        if (!string.IsNullOrEmpty(search))
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}search={search}";

        if (start.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}start={start.Value}";

        if (length.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}length={length.Value}";

        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<BankBranchResponse>>(HttpMethod.Get, $"/v1/Bank/{coreBankId}/list_branch{(string.IsNullOrEmpty(param) ? string.Empty : $"?{param}")}", null));
    }
}
