namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class PdpsettingDetailResponse
{
    public Guid Id { get; set; }
    public long? CorePdpsettingDetailId { get; set; }
    public long? CorePdpsettingId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string FieldName { get; set; }
    public Guid PdpsettingId { get; set; }
    public string Type { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string Value { get; set; }
    public string ValueType { get; set; }
}
#endregion

public interface IPdpsettingDetailService
{
    Task<ObjectResponse<PdpsettingDetailResponse>> Get(Guid id);
    Task<ListResponse<PdpsettingDetailResponse>> List(ListRequest request);
}

public class PdpsettingDetailService : IPdpsettingDetailService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public PdpsettingDetailService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<PdpsettingDetailResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<PdpsettingDetailResponse>>(HttpMethod.Get, $"/v1/PdpsettingDetail/get/{id}", null));
    }

    public async Task<ListResponse<PdpsettingDetailResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<PdpsettingDetailResponse>>(HttpMethod.Post, $"/v1/PdpsettingDetail/list", request));
    }
}
