namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public class InvestmentTransferRequest
{
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public string AuthorizedOfficerName1 { get; set; }
    public string AuthorizedOfficerName2 { get; set; }
    public string AuthorizedOfficerName3 { get; set; }
    public string AuthorizedOfficerPosition1 { get; set; }
    public string AuthorizedOfficerPosition2 { get; set; }
    public string AuthorizedOfficerPosition3 { get; set; }
    public long? CoreParticipantId { get; set; }
    public long? CoreProductId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string DocumentNo { get; set; }
    public string Email { get; set; }
    public DateTime? FormDate { get; set; }
    public string IdCardNumber { get; set; }
    public string MobilePhone { get; set; }
    public string MothersMaidenName { get; set; }
    public string AddressTypeCode { get; set; }
    public string DistrictCode { get; set; }
    public string GenderCode { get; set; }
    public string MunicipalCode { get; set; }
    public string PlaceOfBirthProvinceCode { get; set; }
    public string ProvinceCode { get; set; }
    public string ReligionCode { get; set; }
    public string UrbanVillageCode { get; set; }
    public string Name { get; set; }
    public string ParticipantDocumentNo { get; set; }
    public Guid? ParticipantId { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string PlaceOfBirth { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public decimal? TransferFeeAmount { get; set; }
    public string TransferValueBaseType { get; set; }
    public string ZipCode { get; set; }
    public List<InvestmentTransferItemRequest> Items { get; set; } = new();
}
#endregion

#region Response
public class InvestmentTransferResponse
{
    public Guid Id { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public string AuthorizedOfficerName1 { get; set; }
    public string AuthorizedOfficerName2 { get; set; }
    public string AuthorizedOfficerName3 { get; set; }
    public string AuthorizedOfficerPosition1 { get; set; }
    public string AuthorizedOfficerPosition2 { get; set; }
    public string AuthorizedOfficerPosition3 { get; set; }
    public long? CoreParticipantId { get; set; }
    public long? CoreProductId { get; set; }
    public string ProductName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string DocumentNo { get; set; }
    public string Email { get; set; }
    public DateTime? FormDate { get; set; }
    public string IdCardNumber { get; set; }
    public string MobilePhone { get; set; }
    public string MothersMaidenName { get; set; }
    public MasterValueReferenceModel AddressType { get; set; }
    public MasterValueReferenceModel District { get; set; }
    public MasterValueReferenceModel Gender { get; set; }
    public MasterValueReferenceModel Municipal { get; set; }
    public MasterValueReferenceModel PlaceOfBirthProvince { get; set; }
    public MasterValueReferenceModel Province { get; set; }
    public MasterValueReferenceModel Religion { get; set; }
    public MasterValueReferenceModel UrbanVillage { get; set; }
    public string Name { get; set; }
    public string ParticipantDocumentNo { get; set; }
    public Guid? ParticipantId { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string PlaceOfBirth { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public StatusApproval Status { get; set; }
    public decimal? TransferFeeAmount { get; set; }
    public string TransferValueBaseType { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string ZipCode { get; set; }
}
#endregion

public interface IInvestmentTransferService
{
    Task<ObjectResponse<InvestmentTransferResponse>> Get(Guid id);
    Task<ListResponse<InvestmentTransferResponse>> List(ListRequest request);
    Task<ObjectResponse<Guid>> Add(InvestmentTransferRequest request);
    Task<StatusResponse> Edit(Guid id, InvestmentTransferRequest request);
    Task<StatusResponse> Delete(Guid id);
    Task<StatusResponse> Submit(Guid id);
}

public class InvestmentTransferService : IInvestmentTransferService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public InvestmentTransferService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<InvestmentTransferResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<InvestmentTransferResponse>>(HttpMethod.Get, $"/v1/InvestmentTransfer/get/{id}", null));
    }

    public async Task<ListResponse<InvestmentTransferResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<InvestmentTransferResponse>>(HttpMethod.Post, $"/v1/InvestmentTransfer/list", request));
    }

    public async Task<ObjectResponse<Guid>> Add(InvestmentTransferRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Guid>>(HttpMethod.Post, $"/v1/InvestmentTransfer/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, InvestmentTransferRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/InvestmentTransfer/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/InvestmentTransfer/delete/{id}", null));
    }

    public async Task<StatusResponse> Submit(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/InvestmentTransfer/submit/{id}", null));
    }
}
