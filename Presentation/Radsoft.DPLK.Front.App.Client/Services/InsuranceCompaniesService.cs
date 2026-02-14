namespace Radsoft.DPLK.Front.App.Client.Services;

#region Response
public class InsuranceCompaniesResponse
{
    public Guid Id { get; set; }
    public string AccountHolderName { get; set; }
    public string AccountNumber { get; set; }
    public string Address { get; set; }
    public string BankBranch { get; set; }
    public string BusinessLicenseNumber { get; set; }
    public string CompanyName { get; set; }
    public long? CoreBankId { get; set; }
    public string BankName { get; set; }
    public long CoreInsuranceCompanyId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string PhoneNumber { get; set; }
    public string Status { get; set; }
    public string TaxNumber { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IInsuranceCompaniesService
{
    Task<ObjectResponse<InsuranceCompaniesResponse>> Get(Guid id);
    Task<ListResponse<InsuranceCompaniesResponse>> List(ListRequest request);
}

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
}
