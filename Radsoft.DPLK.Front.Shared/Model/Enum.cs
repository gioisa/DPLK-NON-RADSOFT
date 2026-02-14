namespace Radsoft.DPLK.Front.Shared.Model;

public enum UserRole
{
    Administrator = 1,
    Participant = 2,
    Candidate = 3
}

public enum MasterValueType
{
    Gender,
    MaritalStatus,
    Religion,
    IdType,
    Occupation,
    OccupationStatus,
    SourceOfFund,
    GrossIncome,
    InvestmentPurpose,
    PremiumPaymentFreq,
    BeneficiaryRelation,
    AddressType,
    Municipal,
    Province,
    District,
    UrbanVillage,
    CompanyAsset,
    TypeOfEntity,
    Citizenship,
    PremiumType,
    PensionBenefitType,
    Currency,
    RiskAppetite,
    ContributionFeeType,
    ContributionType,
    AgentType,
    FundType,
    PlaceOfBirth,
    OrganizationType,
    Grade,
    Position,
    ActuarialType,
    ActuarialParticipantType
}

public enum StatusApproval
{
    None,
    Draft,
    ProcessApproval,
    Rejected,
    Active,
    NotActive,
    ProcessApprovalEdit,
    ActiveEdit,
    Approved,
    Canceled,
    Paid,
    UnPaid,
    Pending,
    FormSent,
    Completed,
    Unverificated,
    Verificated,
    Expired
}

public enum ParticipantType
{
    None,
    Individu,
    Group
}

public enum ParticipantStatus
{
    None,
    NonActive,
    Active,
    Passive,
    Retired,
    PassedAway,
    BenefitClaimed
}

public enum ConfigCategory
{
    SETTING,
    EMAIL
}

public enum ProductParticipantType
{
    None,
    All,
    Individu,
    Group
}

public enum ProductContributionType
{
    None,
    All,
    Individu,
    Group
}

public enum ParticipantKelengkapanDokumen
{
    Participant_Formulir_Pendaftaran,
    Participant_Salinan_KTP,
    Participant_Salinan_Kartu_Keluarga,
    Participant_Buku_Tabungan,
    Participant_Salinan_NPWP
}

public enum GroupParticipantKelengkapanDokumen
{
    GroupParticipant_Formulir_Pendaftaran,
    GroupParticipant_Salinan_Akta_Pendirian,
    GroupParticipant_Salinan_Surat_Izin_Usaha,
    GroupParticipant_Salinan_AD_ART_Perusahaan,
    GroupParticipant_Salinan_NPWP,
    GroupParticipant_Salinan_Kartu_Identitas
}

public enum GroupParticipantMemberKelengkapanDokumen
{
    GroupParticipantMember_Salinan_KTP,
    GroupParticipantMember_Salinan_NPWP,
    GroupParticipantMember_Salinan_Kartu_Keluarga,
    GroupParticipantMember_Salinan_Buku_Tabungan
}

public enum FrequencyContribution
{
    None,
    Monthly,
    Annual
}

public enum PaymentMethodType
{
    None,
    LumpsumAndPeriodic,
    LumpSum,
    Periodic
}

public enum PeriodicPaymentType
{
    None,
    DanaPensiun,
    Anuitas
}

public enum SourceOfFundType
{
    None,
    Regular,
    Voluntary
}

public enum PDPSettingColumName
{
    /// <summary>
    /// pensiun normal
    /// </summary>
    NormalRetirementAge,

    /// <summary>
    /// pensiun normal
    /// </summary>
    MinimumWorkingPeriodforRetirement,

    /// <summary>
    /// pembayaran seklaigus
    /// </summary>
    MaximumAmountforLumpSum,

    MaxPartialPaymentPercentAge,
    PartialPaymentYearInterval,
    MaxTransactionNumberforPartialPayment,
    MinimumWorkingPeriodforPartialPayment,

    CalculationOfWorkingPeriodType,
    CalculationOfWorkingPeriodValue,

    LifeCycleMinimumAgeLimit,
    LifeCycleMaximumAgeLimit,
    RewardFactorPercentage,
    EarlyRetirementMinimumAgePOJK27,
    EarlyRetirementMinimumAgePOJK60,
    EarlyRetirementPenalty,
    MinimumWithdrawalLumpSumPostponedRetirement,
    MinimumWithdrawalLumpSumWidower,
    MinimumWithdrawalLumpSumChild,
    MaximumAgeLimitForChildren,
    DisabilitiesPenaltyValue,
    TypesPensionProgramsAllowed,
    MinimumWorkPeriodforContributionRefund,
    IsBenefitRefundOnlyForParticipantContribution,
    PenaltyforContributionRefund,
    MonthlyPeriodicPayment,
    MonthlyAnnuityPeriodicPayment
}

public enum TransferValueBaseType
{
    None,
    Unit,
    Nominal,
    AllUnit
}