namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncParticipantGroupProfile : Profile
{
    public GetSyncParticipantGroupProfile()
    {
        CreateMap<SyncGroupParticipantModel, Data.Model.GroupParticipant>()
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ForMember(a => a.CoreProductId, opt => opt.MapFrom(b => b.ProductId))
            .ForMember(a => a.CoreOrganizationId, opt => opt.MapFrom(b => b.OrganizationId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantAddressModel, Data.Model.GroupParticipantAddress>()
            .ForMember(a => a.GroupParticipantAddressId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantAddressId, opt => opt.MapFrom(b => b.GroupParticipantAddressId))
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantBeneficiaryModel, Data.Model.GroupParticipantBeneficiary>()
            .ForMember(a => a.GroupParticipantBeneficiaryId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantBeneficiaryId, opt => opt.MapFrom(b => b.GroupParticipantBeneficiaryId))
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantBodModel, Data.Model.GroupParticipantBod>()
            .ForMember(a => a.GroupParticipantBodId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantBodId, opt => opt.MapFrom(b => b.GroupParticipantBodId))
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantInvestmentModel, Data.Model.GroupParticipantInvestment>()
            .ForMember(a => a.GroupParticipantInvestmentId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantInvestmentId, opt => opt.MapFrom(b => b.GroupParticipantInvestmentId))
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantMemberModel, Data.Model.GroupParticipantMember>()
            .ForMember(a => a.GroupParticipantMemberId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantMemberId, opt => opt.MapFrom(b => b.GroupParticipantMemberId))
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ForMember(a => a.CoreBankId, opt => opt.MapFrom(b => b.BankId))
            .ForMember(a => a.CoreBankBranchId, opt => opt.MapFrom(b => b.BankBranchId))
            .ReverseMap();
        
        CreateMap<SyncGroupParticipantMemberBeneficiaryModel, Data.Model.GroupParticipantMemberBeneficiary>()
            .ForMember(a => a.GroupParticipantMemberBeneficiaryId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantMemberId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantMemberBeneficiaryId, opt => opt.MapFrom(b => b.GroupParticipantMemberBeneficiaryId))
            .ForMember(a => a.CoreGroupParticipantMemberId, opt => opt.MapFrom(b => b.GroupParticipantMemberId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantMemberRiskProfileModel, Data.Model.GroupParticipantMemberRiskProfile>()
            .ForMember(a => a.GroupParticipantMemberRiskProfileId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantMemberId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantMemberRiskProfileId, opt => opt.MapFrom(b => b.GroupParticipantMemberRiskProfileId))
            .ForMember(a => a.CoreGroupParticipantMemberId, opt => opt.MapFrom(b => b.GroupParticipantMemberId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantMemberRiskProfileAnswerModel, Data.Model.GroupParticipantMemberRiskProfileAnswer>()
            .ForMember(a => a.GroupParticipantMemberRiskProfileAnswerId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantMemberRiskProfileId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantMemberRiskProfileAnswerId, opt => opt.MapFrom(b => b.GroupParticipantMemberRiskProfileAnswerId))
            .ForMember(a => a.CoreGroupParticipantMemberRiskProfileId, opt => opt.MapFrom(b => b.GroupParticipantMemberRiskProfileId))
            .ForMember(a => a.CoreRiskProfileQuestionId, opt => opt.MapFrom(b => b.RiskProfileQuestionId))
            .ForMember(a => a.CoreRiskProfileAnswerId, opt => opt.MapFrom(b => b.RiskProfileAnswerId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantPicModel, Data.Model.GroupParticipantPic>()
            .ForMember(a => a.GroupParticipantPicId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantPicId, opt => opt.MapFrom(b => b.GroupParticipantPicId))
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantRiskProfileModel, Data.Model.GroupParticipantRiskProfile>()
            .ForMember(a => a.GroupParticipantRiskProfileId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantRiskProfileId, opt => opt.MapFrom(b => b.GroupParticipantRiskProfileId))
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantRiskProfileAnswerModel, Data.Model.GroupParticipantRiskProfileAnswer>()
            .ForMember(a => a.GroupParticipantRiskProfileAnswerId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantRiskProfileId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantRiskProfileAnswerId, opt => opt.MapFrom(b => b.GroupParticipantRiskProfileAnswerId))
            .ForMember(a => a.CoreGroupParticipantRiskProfileId, opt => opt.MapFrom(b => b.GroupParticipantRiskProfileId))
            .ForMember(a => a.CoreRiskProfileQuestionId, opt => opt.MapFrom(b => b.RiskProfileQuestionId))
            .ForMember(a => a.CoreRiskProfileAnswerId, opt => opt.MapFrom(b => b.RiskProfileAnswerId))
            .ReverseMap();

        CreateMap<SyncGroupParticipantShareholderModel, Data.Model.GroupParticipantShareholder>()
            .ForMember(a => a.GroupParticipantShareholderId, opt => opt.Ignore())
            .ForMember(a => a.GroupParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreGroupParticipantShareholderId, opt => opt.MapFrom(b => b.GroupParticipantShareholderId))
            .ForMember(a => a.CoreGroupParticipantId, opt => opt.MapFrom(b => b.GroupParticipantId))
            .ReverseMap();

    }
}

public class GetSyncParticipantGroupResponse
{
    public SyncGroupParticipantModel GroupParticipant { get; set; }
    public List<SyncGroupParticipantAddressModel> Addresses { get; set; }
    public List<SyncGroupParticipantBeneficiaryModel> Beneficiaries { get; set; }
    public List<SyncGroupParticipantBodModel> Bods { get; set; }
    public SyncGroupParticipantInvestmentModel Investment { get; set; }
    public List<SyncGroupParticipantMemberModel> Members { get; set; }
    public List<SyncGroupParticipantMemberBeneficiaryModel> MemberBeneficiaries { get; set; }
    public List<SyncGroupParticipantMemberRiskProfileModel> MemberRiskProfiles { get; set; }
    public List<SyncGroupParticipantMemberRiskProfileAnswerModel> MemberRiskProfileAnswers { get; set; }
    public List<SyncGroupParticipantPicModel> Pics { get; set; }
    public SyncGroupParticipantRiskProfileModel RiskProfile { get; set; }
    public List<SyncGroupParticipantRiskProfileAnswerModel> RiskProfileAnswers { get; set; }
    public List<SyncGroupParticipantShareholderModel> Shareholders { get; set; }
}

public class SyncGroupParticipantModel
{
    public long GroupParticipantId { get; set; }
    public long? ProductId { get; set; }
    public long? OrganizationId { get; set; }
    public string DocumentNo { get; set; }
    public string Name { get; set; }
    public DateOnly? EstDate { get; set; }
    public string Email { get; set; }
    public string Tin { get; set; }
    public string EstDeedNo { get; set; }
    public DateOnly? EstDeedDate { get; set; }
    public string NotaryName { get; set; }
    public string LicenseNo { get; set; }
    public string MvCompanyAsset { get; set; }
    public string MvTypeOfEntity { get; set; }
    public string TypeOfEntityOther { get; set; }
    public int? ParticipantQty { get; set; }
    public string Status { get; set; }
}

public class SyncGroupParticipantAddressModel
{
    public long GroupParticipantAddressId { get; set; }
    public long GroupParticipantId { get; set; }
    public string MvAddressType { get; set; }
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string MvUrbanVillage { get; set; }
    public string MvDistrict { get; set; }
    public string MvMunicipal { get; set; }
    public string MvProvince { get; set; }
    public string ZipCode { get; set; }
    public string Phone { get; set; }
    public string Fax { get; set; }
}

public class SyncGroupParticipantBeneficiaryModel
{
    public long GroupParticipantBeneficiaryId { get; set; }
    public long GroupParticipantId { get; set; }
    public string Name { get; set; }
    public int? SharesPct { get; set; }
    public bool? IsDeleted { get; set; }
}

public class SyncGroupParticipantBodModel
{
    public long GroupParticipantBodId { get; set; }
    public long GroupParticipantId { get; set; }
    public string Name { get; set; }
    public string MvCitizenship { get; set; }
    public string Title { get; set; }
    public bool? IsDeleted { get; set; }
}

public class SyncGroupParticipantInvestmentModel
{
    public long GroupParticipantInvestmentId { get; set; }
    public long GroupParticipantId { get; set; }
    public string MvEmployerPremiumType { get; set; }
    public decimal? EmployerPremium { get; set; }
    public string MvPremiumType { get; set; }
    public decimal? Premium { get; set; }
    public string MvPremiumPaymentFreq { get; set; }
    public int? PensionAge { get; set; }
    public string Product { get; set; }
}

public class SyncGroupParticipantMemberModel
{
    public long GroupParticipantMemberId { get; set; }
    public long GroupParticipantId { get; set; }
    public string DocumentNo { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
    public int? PensionAge { get; set; }
    public string IdCardNumber { get; set; }
    public string Tin { get; set; }
    public string MvGender { get; set; }
    public string PlaceOfBirth { get; set; }
    public string AddressLine1 { get; set; }
    public string Rt { get; set; }
    public string Rw { get; set; }
    public string MvUrbanVillage { get; set; }
    public string MvDistrict { get; set; }
    public string MvMunicipal { get; set; }
    public string MvProvince { get; set; }
    public string ZipCode { get; set; }
    public string Email { get; set; }
    public string MobilePhone { get; set; }
    public long? BankId { get; set; }
    public long? BankBranchId { get; set; }
    public string BankAccountName { get; set; }
    public string BankAccountNumber { get; set; }
    public string MvGrade { get; set; }
    public string MvPosition { get; set; }
    public string Status { get; set; }
    public string ParticipantStatus { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateOnly? EffectiveWorkingDate { get; set; }
    public bool? IsRepresentative { get; set; }
    public bool? IsTerminated { get; set; }
}

public class SyncGroupParticipantMemberBeneficiaryModel
{
    public long GroupParticipantMemberBeneficiaryId { get; set; }
    public long GroupParticipantMemberId { get; set; }
    public string Name { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string PlaceOfBirth { get; set; }
    public string IdNumber { get; set; }
    public string MvBeneficiaryRelation { get; set; }
    public bool? IsDeleted { get; set; }
}

public class SyncGroupParticipantMemberRiskProfileModel
{
    public long GroupParticipantMemberRiskProfileId { get; set; }
    public long GroupParticipantMemberId { get; set; }
    public DateOnly Date { get; set; }
    public int? TotalScore { get; set; }
    public string ProfileName { get; set; }
}

public class SyncGroupParticipantMemberRiskProfileAnswerModel
{
    public long GroupParticipantMemberRiskProfileAnswerId { get; set; }
    public long GroupParticipantMemberRiskProfileId { get; set; }
    public long? RiskProfileQuestionId { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public long? RiskProfileAnswerId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public int? Score { get; set; }
}

public class SyncGroupParticipantPicModel
{
    public long GroupParticipantPicId { get; set; }
    public long GroupParticipantId { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
    public string Title { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public bool? IsDeleted { get; set; }
}

public class SyncGroupParticipantRiskProfileModel
{
    public long GroupParticipantRiskProfileId { get; set; }
    public long GroupParticipantId { get; set; }
    public DateOnly Date { get; set; }
    public int? TotalScore { get; set; }
    public string ProfileName { get; set; }
}

public class SyncGroupParticipantRiskProfileAnswerModel
{
    public long GroupParticipantRiskProfileAnswerId { get; set; }
    public long GroupParticipantRiskProfileId { get; set; }
    public long? RiskProfileQuestionId { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public long? RiskProfileAnswerId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public int? Score { get; set; }
}

public class SyncGroupParticipantShareholderModel
{
    public long GroupParticipantShareholderId { get; set; }
    public long GroupParticipantId { get; set; }
    public string Name { get; set; }
    public int? SharesPct { get; set; }
    public bool? IsDeleted { get; set; }
}

