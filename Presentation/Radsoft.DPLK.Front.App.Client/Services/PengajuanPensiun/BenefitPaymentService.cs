namespace Radsoft.DPLK.Front.App.Client.Services;

#region Profile
public class BenefitPaymentProfile : Profile
{
    public BenefitPaymentProfile()
    {
        CreateMap<BenefitPaymentRequest, BenefitPaymentResponse>().ReverseMap();
    }
}
#endregion

#region Request
public class BenefitPaymentRequest
{
    public string AddressLine { get; set; }
    public long? CoreParticipantId { get; set; }
    public long? CoreProductId { get; set; }
    public string District { get; set; }
    public DateTime? EffectiveWorkingDate { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
    public string EmployerName { get; set; }
    public DateTime? FormDate { get; set; }
    public string MobilePhone { get; set; }
    public string Municipal { get; set; }
    public string ActuarialParticipantTypeCode { get; set; }
    public string PensionBenefitTypeCode { get; set; }
    public string Name { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public string PreviousRetirementType { get; set; }
    public string Province { get; set; }
    public DateTime? RetirementDecreeDate { get; set; }
    public string RetirementDecreeNumber { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string Tin { get; set; }
    public DateTime? TransactionDate { get; set; }
    public string UrbanVillage { get; set; }
    public int? YearsOfService { get; set; }
    public string ZipCode { get; set; }
}

public class SubmitPaymentRequest
{
    public Guid IdBenefitPayment { get; set; }
    public List<FileModel> Attachment { get; set; }
}
#endregion

#region Response
public class BenefitPaymentResponse
{
    public Guid Id { get; set; }
    public string AddressLine { get; set; }
    public long? CoreParticipantId { get; set; }
    public string ParticipantName { get; set; }
    public long? CoreProductId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string District { get; set; }
    public DateTime? EffectiveWorkingDate { get; set; }
    public string Email { get; set; }
    public string EmployerName { get; set; }
    public DateTime? FormDate { get; set; }
    public string MobilePhone { get; set; }
    public string Municipal { get; set; }
    public MasterValueReferenceModel ActuarialParticipantType { get; set; }
    public MasterValueReferenceModel PensionBenefitType { get; set; }
    public string Name { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public string PreviousRetirementType { get; set; }
    public string Province { get; set; }
    public DateTime? RetirementDecreeDate { get; set; }
    public string RetirementDecreeNumber { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string Tin { get; set; }
    public DateTime? TransactionDate { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string UrbanVillage { get; set; }
    public int? YearsOfService { get; set; }
    public string ZipCode { get; set; }
    public string DocumentNo { get; set; }
    public StatusApproval Status { get; set; }
}
#endregion

public interface IBenefitPaymentService
{
    Task<ObjectResponse<BenefitPaymentResponse>> Get(Guid id);
    Task<ListResponse<BenefitPaymentResponse>> List(ListRequest request);
    Task<ObjectResponse<Guid>> Add(BenefitPaymentRequest request);
    Task<StatusResponse> Edit(Guid id, BenefitPaymentRequest request);
    Task<StatusResponse> Delete(Guid id);
    Task<ObjectResponse<BenefitPaymentResponse>> Get(long participantId, string participantType);
    Task<ObjectResponse<int>> Count(long participantId);
    Task<StatusResponse> Submit(SubmitPaymentRequest request);
}

public class BenefitPaymentService : IBenefitPaymentService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public BenefitPaymentService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<BenefitPaymentResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<BenefitPaymentResponse>>(HttpMethod.Get, $"/v1/BenefitPayment/get/{id}", null));
    }

    public async Task<ListResponse<BenefitPaymentResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<BenefitPaymentResponse>>(HttpMethod.Post, $"/v1/BenefitPayment/list", request));
    }

    public async Task<ObjectResponse<Guid>> Add(BenefitPaymentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Guid>>(HttpMethod.Post, $"/v1/BenefitPayment/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, BenefitPaymentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/BenefitPayment/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/BenefitPayment/delete/{id}", null));
    }

    public async Task<ObjectResponse<BenefitPaymentResponse>> Get(long participantId, string participantType)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<BenefitPaymentResponse>>(HttpMethod.Get, $"/v1/BenefitPayment/get/{participantId}/{participantType}", null));
    }

    public async Task<ObjectResponse<int>> Count(long participantId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<int>>(HttpMethod.Get, $"/v1/BenefitPayment/count/{participantId}", null));
    }

    public async Task<StatusResponse> Submit(SubmitPaymentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/BenefitPayment/submit", request));
    }
}
