using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.Core.Model;

public class GetGroupParticipantMemberMiniInfoRequest : IRequest<ObjectResponse<GroupParticipantMemberMiniInfoResponse>>
{
    public long GroupParticipantId { get; set; }
    public long GroupParticipantMemberId { get; set; }
}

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
