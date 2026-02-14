namespace Radsoft.DPLK.Front.Core.Model;

public class GetSyncParticipantIndividuProfile : Profile
{
    public GetSyncParticipantIndividuProfile()
    {
        CreateMap<SyncParticipantModel, Data.Model.Participant>()
            .ForMember(a => a.ParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreParticipantId, opt => opt.MapFrom(b => b.ParticipantId))
            .ForMember(a => a.CoreProductId, opt => opt.MapFrom(b => b.ProductId))
            .ForMember(a => a.CoreOrganizationId, opt => opt.MapFrom(b => b.OrganizationId))
            .ReverseMap();

        CreateMap<SyncParticipantAddressModel, Data.Model.ParticipantAddress>()
            .ForMember(a => a.ParticipantAddressId, opt => opt.Ignore())
            .ForMember(a => a.ParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreParticipantAddressId, opt => opt.MapFrom(b => b.ParticipantAddressId))
            .ForMember(a => a.CoreParticipantId, opt => opt.MapFrom(b => b.ParticipantId))
            .ReverseMap();

        CreateMap<SyncParticipantBankAccountModel, Data.Model.ParticipantBankAccount>()
            .ForMember(a => a.ParticipantBankAccountId, opt => opt.Ignore())
            .ForMember(a => a.ParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreParticipantBankAccountId, opt => opt.MapFrom(b => b.ParticipantBankAccountId))
            .ForMember(a => a.CoreParticipantId, opt => opt.MapFrom(b => b.ParticipantId))
            .ForMember(a => a.CoreBankId, opt => opt.MapFrom(b => b.BankId))
            .ForMember(a => a.CoreBankBranchId, opt => opt.MapFrom(b => b.BankBranchId))
            .ReverseMap();

        CreateMap<SyncParticipantBeneficiaryModel, Data.Model.ParticipantBeneficiary>()
            .ForMember(a => a.ParticipantBeneficiaryId, opt => opt.Ignore())
            .ForMember(a => a.ParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreParticipantBeneficiaryId, opt => opt.MapFrom(b => b.ParticipantBeneficiaryId))
            .ForMember(a => a.CoreParticipantId, opt => opt.MapFrom(b => b.ParticipantId))
            .ReverseMap();

        CreateMap<SyncParticipantInvestmentModel, Data.Model.ParticipantInvestment>()
            .ForMember(a => a.ParticipantInvestmentId, opt => opt.Ignore())
            .ForMember(a => a.ParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreParticipantInvestmentId, opt => opt.MapFrom(b => b.ParticipantInvestmentId))
            .ForMember(a => a.CoreParticipantId, opt => opt.MapFrom(b => b.ParticipantId))
            .ReverseMap();


        CreateMap<SyncParticipantRiskProfileModel, Data.Model.ParticipantRiskProfile>()
            .ForMember(a => a.ParticipantRiskProfileId, opt => opt.Ignore())
            .ForMember(a => a.ParticipantId, opt => opt.Ignore())
            .ForMember(a => a.CoreParticipantRiskProfileId, opt => opt.MapFrom(b => b.ParticipantRiskProfileId))
            .ForMember(a => a.CoreParticipantId, opt => opt.MapFrom(b => b.ParticipantId))
            .ReverseMap();


        CreateMap<SyncParticipantRiskProfileAnswerModel, Data.Model.ParticipantRiskProfileAnswer>()
            .ForMember(a => a.ParticipantRiskProfileAnswerId, opt => opt.Ignore())
            .ForMember(a => a.ParticipantRiskProfileId, opt => opt.Ignore())
            .ForMember(a => a.CoreParticipantRiskProfileAnswerId, opt => opt.MapFrom(b => b.ParticipantRiskProfileAnswerId))
            .ForMember(a => a.CoreParticipantRiskProfileId, opt => opt.MapFrom(b => b.ParticipantRiskProfileId))
            .ForMember(a => a.CoreRiskProfileQuestionId, opt => opt.MapFrom(b => b.RiskProfileQuestionId))
            .ForMember(a => a.CoreRiskProfileAnswerId, opt => opt.MapFrom(b => b.RiskProfileAnswerId))
            .ReverseMap();
    }
}

public class GetSyncParticipantIndividuResponse
{
    public SyncParticipantModel Participant { get; set; }
    public List<SyncParticipantAddressModel> Addresses { get; set; }
    public List<SyncParticipantBankAccountModel> BankAccounts { get; set; }
    public List<SyncParticipantBeneficiaryModel> Beneficiaries { get; set; }
    public SyncParticipantInvestmentModel Investment { get; set; }
    public SyncParticipantRiskProfileModel RiskProfile { get; set; }
    public List<SyncParticipantRiskProfileAnswerModel> RiskProfileAnswers { get; set; }
}

public class SyncParticipantModel
{
    public long ParticipantId { get; set; }
    public long? ProductId { get; set; }
    public long? OrganizationId { get; set; }
    public string DocumentNo { get; set; }
    public string Name { get; set; }
    public string NameAlias { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string PlaceOfBirth { get; set; }
    public string MvPlaceOfBirthProvince { get; set; }
    public string MvGender { get; set; }
    public string MvReligion { get; set; }
    public string MvMaritalStatus { get; set; }
    public string MvIdCardType { get; set; }
    public string IdCardNumber { get; set; }
    public string MothersMaidenName { get; set; }
    public string MobilePhone { get; set; }
    public string Email { get; set; }
    public string Tin { get; set; }
    public string CompanyName { get; set; }
    public DateTime? EffectiveWorkingDate { get; set; }
    public string MvOccupation { get; set; }
    public string MvOccupationOther { get; set; }
    public string MvOccupationStatus { get; set; }
    public string MvOccupationStatusOther { get; set; }
    public string MvGrade { get; set; }
    public string MvPosition { get; set; }
    public string Status { get; set; }
    public string ParticipantStatus { get; set; }
    public bool? IsTerminated { get; set; }
}

public class SyncParticipantAddressModel
{
    public long ParticipantAddressId { get; set; }
    public long ParticipantId { get; set; }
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
}

public class SyncParticipantBankAccountModel
{
    public long ParticipantBankAccountId { get; set; }
    public long ParticipantId { get; set; }
    public long? BankId { get; set; }
    public string AccountName { get; set; }
    public string AccountNumber { get; set; }
    public string Branch { get; set; }
    public long? BankBranchId { get; set; }
    public bool? IsDeleted { get; set; }
}

public class SyncParticipantBeneficiaryModel
{
    public long ParticipantBeneficiaryId { get; set; }
    public long ParticipantId { get; set; }
    public string Name { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string PlaceOfBirth { get; set; }
    public string IdNumber { get; set; }
    public string MvBeneficiaryRelation { get; set; }
    public bool? IsDeleted { get; set; }
}

public class SyncParticipantInvestmentModel
{
    public long ParticipantInvestmentId { get; set; }
    public long ParticipantId { get; set; }
    public string MvSourceOfFund { get; set; }
    public string SourceOfFundOther { get; set; }
    public string MvGrossIncome { get; set; }
    public string MvInvestmentPurpose { get; set; }
    public string InvestmentPurposeOther { get; set; }
    public decimal? Premium { get; set; }
    public string MvPremiumPaymentFreq { get; set; }
    public int? PensionAge { get; set; }
    public string Product { get; set; }
}

public class SyncParticipantRiskProfileModel
{
    public long ParticipantRiskProfileId { get; set; }
    public long ParticipantId { get; set; }
    public DateOnly Date { get; set; }
    public int? TotalScore { get; set; }
    public string ProfileName { get; set; }
}

public class SyncParticipantRiskProfileAnswerModel
{
    public long ParticipantRiskProfileAnswerId { get; set; }
    public long ParticipantRiskProfileId { get; set; }
    public long? RiskProfileQuestionId { get; set; }
    public string RiskProfileQuestionText { get; set; }
    public long? RiskProfileAnswerId { get; set; }
    public string RiskProfileAnwserText { get; set; }
    public int? Score { get; set; }
}
