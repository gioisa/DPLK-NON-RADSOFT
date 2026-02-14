namespace Radsoft.DPLK.Front.App.Client.Services;

public class ProductResponse
{
    public Guid Id { get; set; }
    public long CoreId { get; set; }
    public string Code { get; set; }
    public ProductContributionType ContributionType { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Name { get; set; }
    public ProductParticipantType ParticipantType { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public interface IProductService
{
    Task<ObjectResponse<ProductResponse>> Get(long coreId);
    Task<ListResponse<ProductResponse>> List(ListRequest request);
}

public class ProductService : IProductService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ProductService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<ProductResponse>> Get(long coreId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ProductResponse>>(HttpMethod.Get, $"/v1/Product/get_by_core_id/{coreId}", null));
    }

    public async Task<ListResponse<ProductResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ProductResponse>>(HttpMethod.Post, $"/v1/Product/list", request));
    }
}
