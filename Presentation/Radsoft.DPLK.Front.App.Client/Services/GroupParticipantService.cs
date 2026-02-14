using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

#region Profile
public class GroupParticipantMemberProfile : Profile
{
    public GroupParticipantMemberProfile()
    {
        CreateMap<GroupParticipantMemberResponse, GroupParticipantMemberRequest>()
            .ForMember(a => a.GenderCode, opt => opt.MapFrom(b => b.Gender.Code))
            .ForMember(a => a.GradeCode, opt => opt.MapFrom(b => b.Grade.Code))
            .ForMember(a => a.PositionCode, opt => opt.MapFrom(b => b.Position.Code))
            .ForMember(a => a.ProvinceCode, opt => opt.MapFrom(b => b.Province.Code))
            .ForMember(a => a.MunicipalCode, opt => opt.MapFrom(b => b.Municipal.Code))
            .ForMember(a => a.DistrictCode, opt => opt.MapFrom(b => b.District.Code))
            .ForMember(a => a.UrbanVillageCode, opt => opt.MapFrom(b => b.UrbanVillage.Code))
            .ReverseMap();
    }
}
#endregion

#region Request
public class GroupParticipantMemberRequest
{
    public string AddressLine1 { get; set; }
    public string BankAccountName { get; set; }
    public string BankAccountNumber { get; set; }
    public long? CoreBankId { get; set; }
    public long? CoreBankBranchId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime? EffectiveWorkingDate { get; set; }
    public string Email { get; set; }
    [Required]
    public Guid GroupParticipantId { get; set; }
    public string IdCardNumber { get; set; }
    public string MobilePhone { get; set; }
    public string GenderCode { get; set; }
    public string GradeCode { get; set; }
    public string PositionCode { get; set; }
    public string ProvinceCode { get; set; }
    public string MunicipalCode { get; set; }
    public string DistrictCode { get; set; }
    public string UrbanVillageCode { get; set; }
    [Required]
    public string Name { get; set; }
    public string Nip { get; set; }
    public int? PensionAge { get; set; }
    public string PlaceOfBirth { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string Tin { get; set; }
    public string ZipCode { get; set; }
    public GroupParticipantMemberRiskProfileScoringRequest RiskProfile { get; set; }
    public List<RepositoryRequest> Attachments { get; set; } = [];
    public List<Guid> AttachmentDeletedIds { get; set; } = [];
}

public class GroupParticipantMemberRiskProfileScoringRequest : GroupParticipantMemberRiskProfileRequest
{
    public List<GroupParticipantMemberRiskProfileAnswerRequest> Answers { get; set; }
}


public class GroupParticipantMemberRiskProfileRequest
{
    public long? CoreGroupParticipantMemberId { get; set; }
    public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
    [Required]
    public DateTime Date { get; set; }
    [Required]
    public Guid GroupParticipantMemberId { get; set; }
    public string ProfileName { get; set; }
    public int? TotalScore { get; set; }
}

public class GroupParticipantMemberRiskProfileAnswerRequest
{
    public long? CoreGroupParticipantMemberRiskProfileAnswerId { get; set; }
    public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
    public long? CoreRiskProfileAnswerId { get; set; }
    public long? CoreRiskProfileQuestionId { get; set; }
    [Required]
    public Guid GroupParticipantMemberRiskProfileId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public int? Score { get; set; }
}

public class UploadGroupParticipantMemberRequest
{
    public Guid GroupParticipantId { get; set; }
    public long CoreGroupParticipantId { get; set; }
    public FileByteModel File { get; set; }
}
#endregion

#region Response
public class GroupParticipantDetailResponse
{
    public GroupParticipantResponse Info { get; set; }
    public GroupParticipantAddressResponse AddressIdentitas { get; set; }
    public GroupParticipantAddressResponse AddressKorespondensi { get; set; }
}

public class GroupParticipantResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public long? CoreProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public long? CoreOrganizationId { get; set; }
    public string OrganizationName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string DocumentNo { get; set; }
    public string Email { get; set; }
    public DateOnly? EstDate { get; set; }
    public DateOnly? EstDeedDate { get; set; }
    public string EstDeedNo { get; set; }
    public string LicenseNo { get; set; }
    public MasterValueReferenceModel CompanyAsset { get; set; }
    public MasterValueReferenceModel TypeOfEntity { get; set; }
    public string Name { get; set; }
    public string NotaryName { get; set; }
    public int? ParticipantQty { get; set; }
    public string Tin { get; set; }
    public string TypeOfEntityOther { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class GroupParticipantAddressResponse
{
    public Guid Id { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public long? CoreGroupParticipantAddressId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Fax { get; set; }
    public Guid GroupParticipantId { get; set; }
    public MasterValueReferenceModel AddressType { get; set; }
    public MasterValueReferenceModel Province { get; set; }
    public MasterValueReferenceModel Municipal { get; set; }
    public MasterValueReferenceModel District { get; set; }
    public MasterValueReferenceModel UrbanVillage { get; set; }
    public string Phone { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string ZipCode { get; set; }
}

public class GroupParticipantMiniInfoResponse
{
    public string Name { get; set; }
    public string RiskProfileName { get; set; }
    public string Address { get; set; }
}

public class GroupParticipantMemberMiniInfoResponse
{
    public string DocumentNo { get; set; }
    public string Name { get; set; }
    public string Nip { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string CompanyName { get; set; }
    public string CompanyAddress { get; set; }
}

public class GroupParticipantMemberResponse
{
    public Guid Id { get; set; }
    public string AddressLine1 { get; set; }
    public string BankAccountName { get; set; }
    public string BankAccountNumber { get; set; }
    public long? CoreBankId { get; set; }
    public string BankName { get; set; }
    public long? CoreBankBranchId { get; set; }
    public string BankBranchName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid GroupParticipantId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime? EffectiveWorkingDate { get; set; }
    public string DocumentNo { get; set; }
    public string Email { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    public long? CoreOrganizationId { get; set; }
    public string IdCardNumber { get; set; }
    public bool? IsTerminated { get; set; }
    public bool? IsRepresentative { get; set; }
    public string MobilePhone { get; set; }
    public MasterValueReferenceModel Gender { get; set; }
    public MasterValueReferenceModel Province { get; set; }
    public MasterValueReferenceModel Municipal { get; set; }
    public MasterValueReferenceModel District { get; set; }
    public MasterValueReferenceModel UrbanVillage { get; set; }
    public MasterValueReferenceModel Grade { get; set; }
    public MasterValueReferenceModel Position { get; set; }
    public string Name { get; set; }
    public string Nip { get; set; }
    public int? PensionAge { get; set; }
    public string PlaceOfBirth { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public StatusApproval Status { get; set; }
    public ParticipantStatus ParticipantStatus { get; set; }
    public string Tin { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public string ZipCode { get; set; }
}

public class GroupParticipantMemberBeneficiaryResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantMemberBeneficiaryId { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Guid GroupParticipantMemberId { get; set; }
    public string IdNumber { get; set; }
    public bool? IsDeleted { get; set; }
    public string MvBeneficiaryRelation {  get; set; }
    public MasterValueReferenceModel BeneficiaryRelation { get; set; }
    public string Name { get; set; }
    public string PlaceOfBirth { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class GroupParticipantMemberRiskProfileResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime Date { get; set; }
    public Guid GroupParticipantMemberId { get; set; }
    public string ProfileName { get; set; }
    public int? TotalScore { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public List<GroupParticipantMemberRiskProfileAnswerResponse> Answers { get; set; } = [];
}

public class GroupParticipantMemberRiskProfileAnswerResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantMemberRiskProfileAnswerId { get; set; }
    public long? CoreGroupParticipantMemberRiskProfileId { get; set; }
    public long? CoreRiskProfileAnswerId { get; set; }
    public long? CoreRiskProfileQuestionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid GroupParticipantMemberRiskProfileId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public int? Score { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class GroupParticipantBodResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantBodId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid GroupParticipantId { get; set; }
    public bool? IsDeleted { get; set; }
    public MasterValueReferenceModel Citizenship { get; set; }
    public string Name { get; set; }
    public string Title { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class GroupParticipantShareholderResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public long? CoreGroupParticipantShareholderId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid GroupParticipantId { get; set; }
    public bool? IsDeleted { get; set; }
    public string Name { get; set; }
    public int? SharesPct { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class GroupParticipantBeneficiaryResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantBeneficiaryId { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid GroupParticipantId { get; set; }
    public bool? IsDeleted { get; set; }
    public string Name { get; set; }
    public int? SharesPct { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class GroupParticipantPicResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public long? CoreGroupParticipantPicId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public string Email { get; set; }
    public Guid GroupParticipantId { get; set; }
    public bool? IsDeleted { get; set; }
    public string Name { get; set; }
    public string Nip { get; set; }
    public string Phone { get; set; }
    public string Title { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class GroupParticipantInvestmentResponse
{
    public Guid Id { get; set; }
    public long? CoreGroupParticipantId { get; set; }
    public long? CoreGroupParticipantInvestmentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public decimal? EmployerPremium { get; set; }
    public Guid GroupParticipantId { get; set; }
    public MasterValueReferenceModel EmployerPremiumType { get; set; }
    public MasterValueReferenceModel PremiumPaymentFreq { get; set; }
    public MasterValueReferenceModel PremiumType { get; set; }
    public int? PensionAge { get; set; }
    public decimal? Premium { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class UploadGroupParticipantMemberResponse
{
    public List<string> ValidasiResults { get; set; } = [];
}
#endregion

public interface IGroupParticipantService
{
    Task<ObjectResponse<GroupParticipantDetailResponse>> Detail(Guid groupParticipantId);
    Task<ObjectResponse<GroupParticipantMiniInfoResponse>> GetMiniInfo(long groupParticipantId);
    Task<ListResponse<GroupParticipantBodResponse>> BodList(ListRequest request);
    Task<ListResponse<GroupParticipantShareholderResponse>> ShareholderList(ListRequest request);
    Task<ListResponse<GroupParticipantBeneficiaryResponse>> BeneficiaryList(ListRequest request);
    Task<ListResponse<GroupParticipantPicResponse>> PicList(ListRequest request);
    Task<ListResponse<GroupParticipantInvestmentResponse>> InvestmentList(ListRequest request);

    #region Member
    Task<ObjectResponse<GroupParticipantMemberMiniInfoResponse>> MemberGetMiniInfo(long groupParticipantId, long groupParticipantMemberId);
    Task<ListResponse<GroupParticipantMemberResponse>> MemberList(ListRequest request);
    Task<ObjectResponse<GroupParticipantMemberResponse>> MemberDetail(Guid groupParticipantMemberId);
    Task<ListResponse<GroupParticipantMemberBeneficiaryResponse>> MemberBeneficiaryList(ListRequest request);
    Task<ListResponse<GroupParticipantMemberRiskProfileResponse>> MemberRiskProfileList(ListRequest request);
    Task<StatusResponse> MemberAdd(GroupParticipantMemberRequest request);
    Task<StatusResponse> MemberEdit(Guid id, GroupParticipantMemberRequest request);
    Task<ObjectResponse<UploadGroupParticipantMemberResponse>> MemberUpload(UploadGroupParticipantMemberRequest request);
    #endregion
}

public class GroupParticipantService : IGroupParticipantService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupParticipantService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupParticipantDetailResponse>> Detail(Guid groupParticipantId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantDetailResponse>>(HttpMethod.Get, $"/v1/GroupParticipant/detail/{groupParticipantId}", null));
    }

    public async Task<ObjectResponse<GroupParticipantMiniInfoResponse>> GetMiniInfo(long groupParticipantId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantMiniInfoResponse>>(HttpMethod.Get, $"/v1/GroupParticipant/get_mini_info/{groupParticipantId}", null));
    }

    public async Task<ListResponse<GroupParticipantBodResponse>> BodList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantBodResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Bod/list", request));
    }

    public async Task<ListResponse<GroupParticipantShareholderResponse>> ShareholderList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantShareholderResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Shareholder/list", request));
    }

    public async Task<ListResponse<GroupParticipantBeneficiaryResponse>> BeneficiaryList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantBeneficiaryResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Beneficiary/list", request));
    }

    public async Task<ListResponse<GroupParticipantPicResponse>> PicList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantPicResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Pic/list", request));
    }

    public async Task<ListResponse<GroupParticipantInvestmentResponse>> InvestmentList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantInvestmentResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Investment/list", request));
    }

    #region Member
    public async Task<ObjectResponse<GroupParticipantMemberMiniInfoResponse>> MemberGetMiniInfo(long groupParticipantId, long groupParticipantMemberId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantMemberMiniInfoResponse>>(HttpMethod.Get, $"/v1/GroupParticipant/Member/get_mini_info/{groupParticipantId}/{groupParticipantMemberId}", null));
    }

    public async Task<ListResponse<GroupParticipantMemberResponse>> MemberList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantMemberResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Member/list", request));
    }

    public async Task<ObjectResponse<GroupParticipantMemberResponse>> MemberDetail(Guid groupParticipantMemberId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupParticipantMemberResponse>>(HttpMethod.Get, $"/v1/GroupParticipant/Member/detail/{groupParticipantMemberId}", null));
    }

    public async Task<ListResponse<GroupParticipantMemberBeneficiaryResponse>> MemberBeneficiaryList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantMemberBeneficiaryResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Member/beneficiary_list", request));
    }

    public async Task<ListResponse<GroupParticipantMemberRiskProfileResponse>> MemberRiskProfileList(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupParticipantMemberRiskProfileResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Member/risk_profile_list", request));
    }

    public async Task<StatusResponse> MemberAdd(GroupParticipantMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupParticipant/Member/add", request));
    }

    public async Task<StatusResponse> MemberEdit(Guid id, GroupParticipantMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupParticipant/Member/edit/{id}", request));
    }

    public async Task<ObjectResponse<UploadGroupParticipantMemberResponse>> MemberUpload(UploadGroupParticipantMemberRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<UploadGroupParticipantMemberResponse>>(HttpMethod.Post, $"/v1/GroupParticipant/Member/upload", request));
    }
    #endregion
}
