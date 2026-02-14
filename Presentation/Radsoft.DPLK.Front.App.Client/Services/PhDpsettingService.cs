namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class PhDpsettingResponse
{
    public Guid Id { get; set; }
    public decimal? BasicSalary { get; set; }
    public long? CoreOrganizationId { get; set; }
    public long? CorePhDpsettingId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public MasterValueReferenceModel Grade { get; set; }
    public MasterValueReferenceModel Position { get; set; }
    public decimal? Phdp { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IPhDpsettingService
{
    Task<ObjectResponse<PhDpsettingResponse>> Get(Guid id);
    Task<ListResponse<PhDpsettingResponse>> List(ListRequest request);
}

public class PhDpsettingService : IPhDpsettingService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public PhDpsettingService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<PhDpsettingResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<PhDpsettingResponse>>(HttpMethod.Get, $"/v1/PhDpsetting/get/{id}", null));
    }

    public async Task<ListResponse<PhDpsettingResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<PhDpsettingResponse>>(HttpMethod.Post, $"/v1/PhDpsetting/list", request));
    }
}
