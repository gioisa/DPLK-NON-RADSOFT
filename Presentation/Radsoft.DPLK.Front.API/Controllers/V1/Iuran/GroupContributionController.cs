using Microsoft.AspNetCore.Mvc;
using Radsoft.DPLK.Front.Core.Iuran.GroupContribution.Command;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class GroupContributionController : BaseController<GroupContributionController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetGroupContributionByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupContributionListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] GroupContributionRequest request)
    {
        var add_request = _Mapper.Map<AddGroupContributionRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] GroupContributionRequest request)
    {
        var edit_request = _Mapper.Map<EditGroupContributionRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteGroupContributionRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    [HttpGet(template: "get_count_status")]
    public async Task<IActionResult> GetCountStatus(Guid? groupParticipantId)
    {
        var req = new GetCountStatusGroupContributionRequest
        {
            GroupParticipantId = groupParticipantId
        };
        return Wrapper(await _Mediator.Send(req), req);
    }

    [HttpPost(template: "submit_range")]
    public async Task<IActionResult> SubmitRange([FromBody] SubmitGroupContributionOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new SubmitGroupContributionRequest
        {
            Ids = request.Ids,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpDelete(template: "soft_delete_range")]
    public async Task<IActionResult> SoftDeleteRange([FromBody] SoftDeleteRangeGroupContributionOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new SoftDeleteRangeGroupContributionRequest
        {
            Ids = request.Ids,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpGet(template: "get_template_upload_iuran_member")]
    public async Task<IActionResult> TemplateUploadIuranMember()
    {
        return Wrapper(await _Mediator.Send(new GetTemplateUploadMemberGroupContributionRequest()));
    }

    [HttpPost(template: "upload_iuran_member")]
    public async Task<IActionResult> UploadIuranMember([FromBody] UploadMemberGroupContributionOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UploadMemberGroupContributionRequest
        {
            GroupContributionId = request.GroupContributionId,
            File = request.File,
            IsTemp = request.IsTemp,
            ContributionTypeCode = request.ContributionTypeCode,
            ContributionFeeTypeCode = request.ContributionFeeTypeCode,
            ContributionFeeValue = request.ContributionFeeValue,
            RegistrationFee = request.RegistrationFee,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }
}

