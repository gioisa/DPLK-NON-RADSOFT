using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class InvestmentTransferItemRequest
{
    public long? CoreFundId { get; set; }
    public long? CoreFundToId { get; set; }
    public decimal? EmployerUnit { get; set; }
    public decimal? EmployerUnitMaxLimit { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? GrossAmountMaxLimit { get; set; }
    [Required]
    public Guid InvestmentTransferId { get; set; }
    public bool? IsDeleted { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? TransferFeeAmount { get; set; }
    public decimal? Unit { get; set; }
    public decimal? UnitMaxLimit { get; set; }
}
#endregion

#region Response
public class InvestmentTransferItemResponse
{
    public Guid Id { get; set; }
    public long? CoreFundId { get; set; }
    public string FundCode { get; set; }
    public string FundName { get; set; }
    public long? CoreFundToId { get; set; }
    public string FundToCode { get; set; }
    public string FundToName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public decimal? EmployerUnit { get; set; }
    public decimal? EmployerUnitMaxLimit { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? GrossAmountMaxLimit { get; set; }
    public Guid InvestmentTransferId { get; set; }
    public bool? IsDeleted { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? TransferFeeAmount { get; set; }
    public decimal? Unit { get; set; }
    public decimal? UnitMaxLimit { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IInvestmentTransferItemService
{
    Task<ObjectResponse<InvestmentTransferItemResponse>> Get(Guid id);
    Task<ListResponse<InvestmentTransferItemResponse>> List(ListRequest request);
    Task<StatusResponse> Add(InvestmentTransferItemRequest request);
    Task<StatusResponse> Edit(Guid id, InvestmentTransferItemRequest request);
    Task<StatusResponse> Delete(Guid id);
}

public class InvestmentTransferItemService : IInvestmentTransferItemService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public InvestmentTransferItemService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<InvestmentTransferItemResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<InvestmentTransferItemResponse>>(HttpMethod.Get, $"/v1/InvestmentTransferItem/get/{id}", null));
    }

    public async Task<ListResponse<InvestmentTransferItemResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<InvestmentTransferItemResponse>>(HttpMethod.Post, $"/v1/InvestmentTransferItem/list", request));
    }

    public async Task<StatusResponse> Add(InvestmentTransferItemRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/InvestmentTransferItem/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, InvestmentTransferItemRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/InvestmentTransferItem/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/InvestmentTransferItem/delete/{id}", null));
    }
}
