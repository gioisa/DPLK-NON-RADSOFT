namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class ActuarialResponse
{
    public Guid Id { get; set; }
    public long CoreActuarialId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public int? Month { get; set; }
    public MasterValueReferenceModel ActuarialParticipantType { get; set; }
    public MasterValueReferenceModel ActuarialType { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public decimal? Value { get; set; }
    public int? Year { get; set; }
}
#endregion

public interface IActuarialService
{
    Task<ObjectResponse<ActuarialResponse>> GetByCoreId(long id);
    Task<ListResponse<ActuarialResponse>> List(ListRequest request);
}

public class ActuarialService : IActuarialService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ActuarialService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ActuarialResponse>> GetByCoreId(long id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ActuarialResponse>>(HttpMethod.Get, $"/v1/Actuarial/get_core_id/{id}", null));
    }

    public async Task<ListResponse<ActuarialResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ActuarialResponse>>(HttpMethod.Post, $"/v1/Actuarial/list", request));
    }
}
