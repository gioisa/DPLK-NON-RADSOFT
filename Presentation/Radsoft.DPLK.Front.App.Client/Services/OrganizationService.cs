namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class OrganizationResponse
{
    public Guid Id { get; set; }
    public long CoreOrganizationId { get; set; }
    public long? CoreOrganizationParentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Email { get; set; }
    public DateOnly? EstDate { get; set; }
    public string EstDeedNo { get; set; }
    public int Level { get; set; }
    public string LicenseNo { get; set; }
    public MasterValueReferenceModel CompanyAsset { get; set; }
    public MasterValueReferenceModel OrganizationType { get; set; }
    public MasterValueReferenceModel TypeOfEntity { get; set; }
    public string TypeOfEntityOther { get; set; }
    public string NotaryName { get; set; }
    public string OrganizationName { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IOrganizationService
{
    Task<ObjectResponse<OrganizationResponse>> Get(Guid id);
    Task<ListResponse<OrganizationResponse>> List(ListRequest request);
}

public class OrganizationService : IOrganizationService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public OrganizationService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<OrganizationResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<OrganizationResponse>>(HttpMethod.Get, $"/v1/Organization/get/{id}", null));
    }

    public async Task<ListResponse<OrganizationResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<OrganizationResponse>>(HttpMethod.Post, $"/v1/Organization/list", request));
    }
}
