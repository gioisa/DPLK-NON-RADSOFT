namespace Radsoft.DPLK.Front.App.Client.Services.PengajuanPensiun;

#region Response
public class DocumentPaymentResponse
{
    public Guid Id { get; set; }
    public bool Active { get; set; }
    public string Code { get; set; }
    public long CoreProductId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Description { get; set; }
    public string FileExtension { get; set; }
    public long FileMaxSize { get; set; }
    public bool IsMandatory { get; set; }
    public string MasterValueCode { get; set; }
    public string MasterValueText { get; set; }
    public int Sort { get; set; }
    public string Title { get; set; }
    public string Type { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}
#endregion

public interface IDocumentPaymentService
{
    Task<ObjectResponse<DocumentPaymentResponse>> Get(Guid id);
    Task<ListResponse<DocumentPaymentResponse>> List(ListRequest request);
}

public class DocumentPaymentService : IDocumentPaymentService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public DocumentPaymentService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<DocumentPaymentResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<DocumentPaymentResponse>>(HttpMethod.Get, $"/v1/DocumentPayment/get/{id}", null));
    }

    public async Task<ListResponse<DocumentPaymentResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<DocumentPaymentResponse>>(HttpMethod.Post, $"/v1/DocumentPayment/list", request));
    }
}
