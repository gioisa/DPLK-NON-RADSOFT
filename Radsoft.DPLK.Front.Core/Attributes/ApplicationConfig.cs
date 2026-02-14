namespace Radsoft.DPLK.Front.Core.Attributes;

public class ApplicationConfig
{
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public string SecretKey { get; set; }
    public string AppUrl { get; set; }
    public string ApiUrl { get; set; }
    public IntegrationConfig Integration { get; set; }
}

public class IntegrationConfig
{
    public IntegrationCoreConfig Core { get; set; }
}

public class IntegrationCoreConfig
{
    public string ApiUrl { get; set; }
    public string ApiTokenKeyName { get; set; }
    public string ApiTokenKeyValue { get; set; }
    public IntegrationCoreEndpointConfig Endpoint { get; set; }
}

public class IntegrationCoreEndpointConfig
{
    public string VerificationIndividu { get; set; }
    public string VerificationGroupPic { get; set; }
    public string VerificationGroupMember { get; set; }
    public string CheckIndividu { get; set; }
    public string CheckGroup { get; set; }
    public string ParticipantSubmit { get; set; }
    public string ParticipantStatus { get; set; }
    public string SyncContributionIndividu { get; set; }
    public string SyncContributionGroupPic { get; set; }
    public string SyncContributionGroupMember { get; set; }
    public string SyncFundPositionIndividu { get; set; }
    public string SyncFundPositionGroupPic { get; set; }
    public string SyncFundPositionGroupMember { get; set; }
    public string SyncParticipantIndividu { get; set; }
    public string SyncParticipantGroup { get; set; }
    public string GroupContributionSubmit { get; set; }
    public string SyncRepository { get; set; }
    public string ParticipantChangeRequest { get; set; }
    public string SyncFund { get; set; }
    public string GroupParticipantMemberAdd { get; set; }
    public string GroupParticipantMemberEdit { get; set; }
    public string GroupParticipantMemberUpload { get; set; }
    public string SyncParticipantGroupMember { get; set; }
}

public class SettingConfig
{
    public int IdleTimeMinutes { get; set; }
    public int MaxLoginRetry { get; set; }
    public string PasswordDefault { get; set; }
    public int PasswordExpiredDays { get; set; }
    public int PasswordMinimumLength { get; set; }
    public bool PasswordMinimumOneNumber { get; set; }
    public bool PasswordMinimumSpecialCharacter { get; set; }
    public bool PasswordMinimumUpperLowerCaseLetter { get; set; }
    public bool PasswordResetFirstLogin { get; set; }
    public int SessionExpiredMinutes { get; set; }
    public int UserExpiredDays { get; set; }
}

public class EmailConfig
{
    public string Smtp { get; set; }
    public string Sender { get; set; }
    public string Password { get; set; }
    public int Port { get; set; }
}