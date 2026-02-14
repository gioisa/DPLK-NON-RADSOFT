namespace Radsoft.DPLK.Front.App.Client.Services;

public class InsuranceCompaniesService : IInsuranceCompaniesService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public InsuranceCompaniesService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<InsuranceCompaniesResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<InsuranceCompaniesResponse>>(HttpMethod.Get, $"/v1/InsuranceCompanies/get/{id}", null));
    }

    public async Task<ListResponse<InsuranceCompaniesResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<InsuranceCompaniesResponse>>(HttpMethod.Post, $"/v1/InsuranceCompanies/list", request));
    }

    public async Task<StatusResponse> Add(InsuranceCompaniesRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/InsuranceCompanies/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, InsuranceCompaniesRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/InsuranceCompanies/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete (Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/InsuranceCompanies/delete/{id}", null));
    }

    
}

