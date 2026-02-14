namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class MasterValueResponse
{
    public Guid Id { get; set; }
    public long CoreId { get; set; }
    public MasterValueType Type { get; set; }
    public string Code { get; set; }
    public string Value { get; set; }
    public int Ordinal { get; set; }
}

public class MasterValueReferenceResponse
{
    public Guid Id { get; set; }
    public long CoreId { get; set; }
    public MasterValueType Type { get; set; }
    public string Code { get; set; }
    public string Value { get; set; }
    public int Ordinal { get; set; }
}
#endregion

public interface IMasterValueService
{
    Task<ListResponse<MasterValueReferenceResponse>> ReferenceList(MasterValueType type, Guid? id = null, long? coreId = null, long? parentId = null, string code = null, string search = null, int? start = null, int? length = null);
}

public class MasterValueService : IMasterValueService
{
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public MasterValueService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }

    public async Task<ListResponse<MasterValueReferenceResponse>> ReferenceList(MasterValueType type, Guid? id = null, long? coreId = null, long? parentId = null, string code = null, string search = null, int? start = null, int? length = null)
    {
        string param = string.Empty;
        if (id.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}id={id.Value}";

        if (coreId.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}coreId={coreId.Value}";

        if (parentId.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}parentId={parentId.Value}";

        if (!string.IsNullOrEmpty(code))
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}code={code}";

        if (!string.IsNullOrEmpty(search))
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}search={search}";

        if (start.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}start={start.Value}";

        if (length.HasValue)
            param += $"{(string.IsNullOrEmpty(param) ? string.Empty : "&")}length={length.Value}";

        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<MasterValueReferenceResponse>>(HttpMethod.Get, $"/v1/MasterValue/reference_list/{type}{(string.IsNullOrEmpty(param) ? string.Empty : $"?{param}")}", null));
    }
}
