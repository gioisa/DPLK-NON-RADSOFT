using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

#region Profile
public class ParticipantProfile : Profile
{
    public ParticipantProfile()
    {
        CreateMap<ParticipantResponse, ParticipantRequest>()
            .ForMember(a => a.GenderCode, opt => opt.MapFrom(b => b.Gender.Code))
            .ForMember(a => a.IdCardTypeCode, opt => opt.MapFrom(b => b.IdCardType.Code))
            .ForMember(a => a.MaritalStatusCode, opt => opt.MapFrom(b => b.MaritalStatus.Code))
            .ForMember(a => a.OccupationCode, opt => opt.MapFrom(b => b.Occupation.Code))
            .ForMember(a => a.OccupationStatusCode, opt => opt.MapFrom(b => b.OccupationStatus.Code))
            .ForMember(a => a.PlaceOfBirthProvinceCode, opt => opt.MapFrom(b => b.PlaceOfBirthProvince.Code))
            .ForMember(a => a.ReligionCode, opt => opt.MapFrom(b => b.Religion.Code))
            .ReverseMap();
    }
}

public class ParticipantAddressProfile : Profile
{
    public ParticipantAddressProfile()
    {
        CreateMap<ParticipantAddressResponse, ParticipantAddressRequest>()
            .ForMember(a => a.AddressTypeCode, opt => opt.MapFrom(b => b.AddressType.Code))
            .ForMember(a => a.ProvinceCode, opt => opt.MapFrom(b => b.Province.Code))
            .ForMember(a => a.MunicipalCode, opt => opt.MapFrom(b => b.Municipal.Code))
            .ForMember(a => a.DistrictCode, opt => opt.MapFrom(b => b.District.Code))
            .ForMember(a => a.UrbanVillageCode, opt => opt.MapFrom(b => b.UrbanVillage.Code))
            .ReverseMap();
    }
}
#endregion

#region Request
public class ParticipantRequest
{
    public string CompanyName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime? EffectiveWorkingDate { get; set; }
    public string Email { get; set; }
    public string IdCardNumber { get; set; }
    public string MobilePhone { get; set; }
    public string MothersMaidenName { get; set; }
    public string GenderCode { get; set; }
    public string IdCardTypeCode { get; set; }
    public string MaritalStatusCode { get; set; }
    public string OccupationCode { get; set; }
    public string OccupationOther { get; set; }
    public string OccupationStatusCode { get; set; }
    public string OccupationStatusOther { get; set; }
    public string PlaceOfBirthProvinceCode { get; set; }
    public string ReligionCode { get; set; }
    [Required]
    public string Name { get; set; }
    public string NameAlias { get; set; }
    public string PlaceOfBirth { get; set; }
    public long? CoreProductId { get; set; }
    public string Tin { get; set; }
}

public class ParticipantAddressRequest
{
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public string AddressTypeCode { get; set; }
    public string ProvinceCode { get; set; }
    public string MunicipalCode { get; set; }
    public string DistrictCode { get; set; }
    public string UrbanVillageCode { get; set; }
    public string Phone { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string ZipCode { get; set; }
}

public class ParticipantInformasiPribadiRequest
{
    public ParticipantRequest Identitas { get; set; }
    public ParticipantAddressRequest AddressIdentitas { get; set; }
    public ParticipantAddressRequest AddressKantor { get; set; }
    public ParticipantAddressRequest AddressKorespondensi { get; set; }
}

public class EditParticipantInformasiPribadiRequest : ParticipantInformasiPribadiRequest
{
    public Guid ParticipantId { get; set; }
    public Guid ParticipantAddressIdentitasId { get; set; }
    public Guid ParticipantAddressKorespondasiId { get; set; }
    public Guid ParticipantAddressKantorId { get; set; }
}

public partial class ParticipantRiskProfileRequest
{
    public Guid ParticipantId { get; set; }
    public string ProfileName { get; set; }
    public int? TotalScore { get; set; }
    public List<ParticipantRiskProfileAnswerRequest> Answer { get; set; } = [];
}

public partial class ParticipantRiskProfileAnswerRequest
{
    public long? CoreRiskProfileAnswerId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public long? CoreRiskProfileQuestionId { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public int? Score { get; set; }
}

public class ParticipantInvestmentRequest
{
    public string InvestmentPurposeOther { get; set; }
    public string GrossIncomeCode { get; set; }
    public string InvestmentPurposeCode { get; set; }
    public string PremiumPaymentFreqCode { get; set; }
    public string SourceOfFundCode { get; set; }
    public int? PensionAge { get; set; }
    public decimal? Premium { get; set; }
    public string SourceOfFundOther { get; set; }
    public Guid ParticipantId { get; set; }
}

public class ParticipantBankAccountRequest
{
    public string AccountName { get; set; }
    public string AccountNumber { get; set; }
    public long? BankBranchId { get; set; }
    public long? BankId { get; set; }
    public Guid ParticipantId { get; set; }
}
#endregion

#region Response
public class GetParticipantRegistrationInfoResponse
{
    public Guid ParticipantId { get; set; }
    public StatusApproval StatusParticipant { get; set; }
}

public class ParticipantResponse
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string DocumentNo { get; set; }
    public DateTime? EffectiveWorkingDate { get; set; }
    public string Email { get; set; }
    public string IdCardNumber { get; set; }
    public string MobilePhone { get; set; }
    public string MothersMaidenName { get; set; }
    public MasterValueReferenceModel Gender { get; set; }
    public MasterValueReferenceModel IdCardType { get; set; }
    public MasterValueReferenceModel MaritalStatus { get; set; }
    public MasterValueReferenceModel Occupation { get; set; }
    public MasterValueReferenceModel Grade { get; set; }
    public MasterValueReferenceModel Position { get; set; }
    public string OccupationOther { get; set; }
    public MasterValueReferenceModel OccupationStatus { get; set; }
    public string OccupationStatusOther { get; set; }
    public MasterValueReferenceModel PlaceOfBirthProvince { get; set; }
    public MasterValueReferenceModel Religion { get; set; }
    public string Name { get; set; }
    public string NameAlias { get; set; }
    public long? CoreParticipantId { get; set; }
    public string PlaceOfBirth { get; set; }
    public long? CoreProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public long? CoreOrganizationId { get; set; }
    public string OrganizationName { get; set; }
    public string Tin { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class ParticipantAddressResponse
{
    public Guid Id { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid ParticipantId { get; set; }
    public MasterValueReferenceModel AddressType { get; set; }
    public MasterValueReferenceModel Province { get; set; }
    public MasterValueReferenceModel Municipal { get; set; }
    public MasterValueReferenceModel District { get; set; }
    public MasterValueReferenceModel UrbanVillage { get; set; }
    public long? CoreParticipantAddressId { get; set; }
    public long? CoreParticipantId { get; set; }
    public string Phone { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string ZipCode { get; set; }
}

public class ParticipantInformasiPribadiIdResponse
{
    public Guid ParticipantId { get; set; }
    public Guid ParticipantAddressIdentitasId { get; set; }
    public Guid ParticipantAddressKantorId { get; set; }
    public Guid ParticipantAddressKorespondensiId { get; set; }
}

public class ParticipantInformasiPribadiResponse
{
    public ParticipantResponse Info { get; set; }
    public ParticipantAddressResponse AddressIdentitas { get; set; }
    public ParticipantAddressResponse AddressKantor { get; set; }
    public ParticipantAddressResponse AddressKorespondensi { get; set; }
}

public class ParticipantRiskProfileResponse
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid ParticipantId { get; set; }
    public DateTime Date { get; set; }
    public long? CoreParticipantId { get; set; }
    public long? CoreParticipantRiskProfileId { get; set; }
    public string ProfileName { get; set; }
    public int? TotalScore { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public List<ParticipantRiskProfileAnswerResponse> Answers { get; set; } = [];
}

public class ParticipantRiskProfileAnswerResponse
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid ParticipantRiskProfileId { get; set; }
    public long? CoreParticipantRiskProfileAnswerId { get; set; }
    public long? CoreParticipantRiskProfileId { get; set; }
    public long? CoreRiskProfileAnswerId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public long? CoreRiskProfileQuestionId { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public int? Score { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class ParticipantInvestmentResponse
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid ParticipantId { get; set; }
    public string InvestmentPurposeOther { get; set; }
    public MasterValueReferenceModel GrossIncome { get; set; }
    public MasterValueReferenceModel InvestmentPurpose { get; set; }
    public MasterValueReferenceModel PremiumPaymentFreq { get; set; }
    public MasterValueReferenceModel SourceOfFund { get; set; }
    public long? CoreParticipantId { get; set; }
    public long? CoreParticipantInvestmentId { get; set; }
    public int? PensionAge { get; set; }
    public decimal? Premium { get; set; }
    public string SourceOfFundOther { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class ParticipantBankAccountResponse
{
    public Guid Id { get; set; }
    public string AccountName { get; set; }
    public string AccountNumber { get; set; }
    public long? CoreBankBranchId { get; set; }
    public string BankBranchName { get; set; }
    public long? CoreBankId { get; set; }
    public string BankName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid ParticipantId { get; set; }
    public long? CoreParticipantBankAccountId { get; set; }
    public long? CoreParticipantId { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class ParticipantBeneficiaryResponse
{
    public Guid Id { get; set; }
    public long? CoreParticipantBeneficiaryId { get; set; }
    public long? CoreParticipantId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string IdNumber { get; set; }
    public bool? IsDeleted { get; set; }
    public string MvBeneficiaryRelation { get; set; }
    public MasterValueReferenceModel BeneficiaryRelation { get; set; }
    public string Name { get; set; }
    public Guid ParticipantId { get; set; }
    public string PlaceOfBirth { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class ParticipantMiniInfoResponse
{
    public string Name { get; set; }
    public string DocumentNo { get; set; }
    public string IdCardNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string RiskProfileName { get; set; }
}
#endregion

public interface IParticipantService
{
    #region Informasi Pribadi
    Task<ObjectResponse<GetParticipantRegistrationInfoResponse>> RegistrationInfo();
    Task<ObjectResponse<ParticipantInformasiPribadiIdResponse>> InformasiPribadiAdd(ParticipantInformasiPribadiRequest request);
    Task<ObjectResponse<ParticipantInformasiPribadiIdResponse>> InformasiPribadiEdit(EditParticipantInformasiPribadiRequest request);
    Task<ObjectResponse<ParticipantInformasiPribadiResponse>> InformasiPribadiGet(Guid participantId);
    #endregion

    #region Risk Profile
    Task<StatusResponse> RiskProfileSave(ParticipantRiskProfileRequest request);
    Task<ListResponse<ParticipantRiskProfileResponse>> RiskProfileList(ListRequest request);
    #endregion

    #region Iuran Investment
    Task<ListResponse<ParticipantInvestmentResponse>> InvestmentList(ListRequest request);
    Task<ObjectResponse<Guid>> InvestmentAdd(ParticipantInvestmentRequest request);
    Task<ObjectResponse<Guid>> InvestmentEdit(Guid id, ParticipantInvestmentRequest request);
    #endregion

    #region Bank Account
    Task<ListResponse<ParticipantBankAccountResponse>> BankAccountList(ListRequest request);
    Task<StatusResponse> BankAccountAdd(ParticipantBankAccountRequest request);
    Task<StatusResponse> BankAccountEdit(Guid id, ParticipantBankAccountRequest request);
    Task<StatusResponse> BankAccountDelete(Guid id);
    #endregion

    #region Beneficiary
    Task<ListResponse<ParticipantBeneficiaryResponse>> BeneficiaryList(ListRequest request);
    #endregion

    Task<StatusResponse> Submit();
    Task<ObjectResponse<ParticipantMiniInfoResponse>> GetMiniInfo(long participantId);
}

public class ParticipantService : IParticipantService
{
    #region Field and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public ParticipantService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    #region Informasi Pribadi
    public async Task<ObjectResponse<GetParticipantRegistrationInfoResponse>> RegistrationInfo()
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GetParticipantRegistrationInfoResponse>>(HttpMethod.Get, "/v1/Participant/registration_info", null));
    }

    public async Task<ObjectResponse<ParticipantInformasiPribadiIdResponse>> InformasiPribadiAdd(ParticipantInformasiPribadiRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantInformasiPribadiIdResponse>>(HttpMethod.Post, "/v1/Participant/informasi_pribadi_add", request));
    }

    public async Task<ObjectResponse<ParticipantInformasiPribadiIdResponse>> InformasiPribadiEdit(EditParticipantInformasiPribadiRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantInformasiPribadiIdResponse>>(HttpMethod.Post, "/v1/Participant/informasi_pribadi_edit", request));
    }

    public async Task<ObjectResponse<ParticipantInformasiPribadiResponse>> InformasiPribadiGet(Guid participantId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantInformasiPribadiResponse>>(HttpMethod.Get, $"/v1/Participant/informasi_pribadi_get/{participantId}", null));
    }
    #endregion

    #region Risk Profile
    public async Task<StatusResponse> RiskProfileSave(ParticipantRiskProfileRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Participant/risk_profile_save", request));
    }

    public async Task<ListResponse<ParticipantRiskProfileResponse>> RiskProfileList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantRiskProfileResponse>>(HttpMethod.Post, $"/v1/Participant/risk_profile_list", request));
    }
    #endregion

    #region Iuran Investment
    public async Task<ListResponse<ParticipantInvestmentResponse>> InvestmentList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantInvestmentResponse>>(HttpMethod.Post, $"/v1/Participant/investment_list", request));
    }

    public async Task<ObjectResponse<Guid>> InvestmentAdd(ParticipantInvestmentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Guid>>(HttpMethod.Post, $"/v1/Participant/investment_add", request));
    }

    public async Task<ObjectResponse<Guid>> InvestmentEdit(Guid id, ParticipantInvestmentRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Guid>>(HttpMethod.Put, $"/v1/Participant/investment_edit/{id}", request));
    }
    #endregion

    #region Bank Account
    public async Task<ListResponse<ParticipantBankAccountResponse>> BankAccountList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantBankAccountResponse>>(HttpMethod.Post, $"/v1/Participant/bank_account_list", request));
    }

    public async Task<StatusResponse> BankAccountAdd(ParticipantBankAccountRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Participant/bank_account_add", request));
    }

    public async Task<StatusResponse> BankAccountEdit(Guid id, ParticipantBankAccountRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/Participant/bank_account_edit/{id}", request));
    }

    public async Task<StatusResponse> BankAccountDelete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/Participant/bank_account_delete/{id}", null));
    }
    #endregion

    #region Beneficiary
    public async Task<ListResponse<ParticipantBeneficiaryResponse>> BeneficiaryList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<ParticipantBeneficiaryResponse>>(HttpMethod.Post, $"/v1/Participant/beneficiary_list", request));
    }
    #endregion

    public async Task<StatusResponse> Submit()
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/Participant/submit", null));
    }

    public async Task<ObjectResponse<ParticipantMiniInfoResponse>> GetMiniInfo(long participantId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<ParticipantMiniInfoResponse>>(HttpMethod.Get, $"/v1/Participant/get_mini_info/{participantId}", null));
    }
}
