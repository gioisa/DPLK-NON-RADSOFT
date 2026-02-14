using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Services;

#region Request
public partial class GroupContributionRequest
{
    public DateTime? ContributionDate { get; set; }
    public long? CoreCashRefId { get; set; }
    public Guid? GroupContributionPaymentCodeId { get; set; }
    [Required]
    public Guid GroupParticipantId { get; set; }
    public string ContributionTypeCode { get; set; }
    public DateTime? PaymentDate { get; set; }
    public long? CoreProductId { get; set; }
    public bool IsDraft { get; set; }
    public string ContributionFeeTypeCode { get; set; }
    public List<GroupContributionMemberItemRequest> Members { get; set; } = [];
}

public class GroupContributionMemberItemRequest
{
    public Guid GroupParticipantMemberId { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public decimal? RegistrationFee { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? EmployerNetAmount { get; set; }
}

public class SubmitGroupContributionRequest
{
    public List<Guid> Ids { get; set; } = [];
}

public class SoftDeleteRangeGroupContributionRequest
{
    public List<Guid> Ids { get; set; } = [];
}

public class UploadMemberGroupContributionRequest
{
    public Guid GroupContributionId { get; set; }
    public FileModel File { get; set; }
    public bool IsTemp { get; set; }
    public string ContributionTypeCode { get; set; }
    public string ContributionFeeTypeCode { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public decimal? RegistrationFee { get; set; }
}
#endregion

#region Response
public class GroupContributionResponse
{
    public Guid Id { get; set; }
    public DateTime? ContributionDate { get; set; }
    public long? CoreCashRefId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public Guid? GroupContributionPaymentCodeId { get; set; }
    public Guid GroupParticipantId { get; set; }
    public MasterValueReferenceModel ContributionType { get; set; }
    public MasterValueReferenceModel ContributionFeeType { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string PaymentCode { get; set; }
    public long? CoreProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public decimal? TotalContributionFeeValue { get; set; }
    public decimal? TotalEmployerGrossAmount { get; set; }
    public decimal? TotalGrossAmount { get; set; }
    public decimal? TotalEmployerNetAmount { get; set; }
    public decimal? TotalNetAmount { get; set; }
    public decimal? TotalRegistrationFee { get; set; }
    public StatusApproval Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
}

public class UploadMemberGroupContributionResponse
{
    public List<UploadMemberGroupContributionMemberResponse> Members { get; set; } = [];
    public List<string> ValidasiResults { get; set; } = [];
}

public class UploadMemberGroupContributionMemberResponse
{
    public Guid GroupParticipantMemberId { get; set; }
    public string Nip { get; set; }
    public string Name { get; set; }
    public decimal? GrossAmount { get; set; }
    public decimal? EmployerGrossAmount { get; set; }
    public decimal? ContributionFeeValue { get; set; }
    public decimal? RegistrationFee { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? EmployerNetAmount { get; set; }

}
#endregion

public interface IGroupContributionService
{
    Task<ObjectResponse<GroupContributionResponse>> Get(Guid id);
    Task<ListResponse<GroupContributionResponse>> List(ListRequest request);
    Task<StatusResponse> Add(GroupContributionRequest request);
    Task<StatusResponse> Edit(Guid id, GroupContributionRequest request);
    Task<StatusResponse> Delete(Guid id);
    Task<ObjectResponse<Dictionary<string, int>>> GetCountStatus(Guid? groupParticipantId);
    Task<StatusResponse> SubmitRange(SubmitGroupContributionRequest request);
    Task<StatusResponse> SoftDeleteRange(SoftDeleteRangeGroupContributionRequest request);
    Task<ObjectResponse<FileModel>> GetTemplateUploadIuranMember();
    Task<ObjectResponse<UploadMemberGroupContributionResponse>> UploadIuranMember(UploadMemberGroupContributionRequest request);
}

public class GroupContributionService : IGroupContributionService
{
    #region Fields and Constructor
    private readonly ITokenHttpRequestHelper _TokenHttpRequestHelper;

    public GroupContributionService(ITokenHttpRequestHelper tokenHttpRequestHelper)
    {
        _TokenHttpRequestHelper = tokenHttpRequestHelper;
    }
    #endregion

    public async Task<ObjectResponse<GroupContributionResponse>> Get(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<GroupContributionResponse>>(HttpMethod.Get, $"/v1/GroupContribution/get/{id}", null));
    }

    public async Task<ListResponse<GroupContributionResponse>> List(ListRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ListResponse<GroupContributionResponse>>(HttpMethod.Post, $"/v1/GroupContribution/list", request));
    }

    public async Task<StatusResponse> Add(GroupContributionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupContribution/add", request));
    }

    public async Task<StatusResponse> Edit(Guid id, GroupContributionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Put, $"/v1/GroupContribution/edit/{id}", request));
    }

    public async Task<StatusResponse> Delete(Guid id)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContribution/delete/{id}", null));
    }

    public async Task<ObjectResponse<Dictionary<string, int>>> GetCountStatus(Guid? groupParticipantId)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<Dictionary<string, int>>>(HttpMethod.Get, $"/v1/GroupContribution/get_count_status?groupParticipantId={groupParticipantId}", null));
    }

    public async Task<StatusResponse> SubmitRange(SubmitGroupContributionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Post, $"/v1/GroupContribution/submit_range", request));
    }

    public async Task<StatusResponse> SoftDeleteRange(SoftDeleteRangeGroupContributionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<StatusResponse>(HttpMethod.Delete, $"/v1/GroupContribution/soft_delete_range", request));
    }

    public async Task<ObjectResponse<FileModel>> GetTemplateUploadIuranMember()
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<FileModel>>(HttpMethod.Get, $"/v1/GroupContribution/get_template_upload_iuran_member", null));
    }

    public async Task<ObjectResponse<UploadMemberGroupContributionResponse>> UploadIuranMember(UploadMemberGroupContributionRequest request)
    {
        return _TokenHttpRequestHelper.Response(await _TokenHttpRequestHelper.DoRequest<ObjectResponse<UploadMemberGroupContributionResponse>>(HttpMethod.Post, $"/v1/GroupContribution/upload_iuran_member", request));
    }
}
