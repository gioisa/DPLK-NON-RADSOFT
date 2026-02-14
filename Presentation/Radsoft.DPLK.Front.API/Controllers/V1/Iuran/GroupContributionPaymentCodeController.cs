using Microsoft.AspNetCore.Mvc;
using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class GroupContributionPaymentCodeController : BaseController<GroupContributionPaymentCodeController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetGroupContributionPaymentCodeByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupContributionPaymentCodeListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] GroupContributionPaymentCodeRequest request)
    {
        var add_request = _Mapper.Map<AddGroupContributionPaymentCodeRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] GroupContributionPaymentCodeRequest request)
    {
        var edit_request = _Mapper.Map<EditGroupContributionPaymentCodeRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteGroupContributionPaymentCodeRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    [HttpGet(template: "get_count_status")]
    public async Task<IActionResult> GetCountStatus(Guid? groupParticipantId)
    {
        var req = new GetCountStatusGroupContributionPaymentCodeRequest
        {
            GroupParticipantId = groupParticipantId
        };
        return Wrapper(await _Mediator.Send(req), req);
    }

    [HttpPost(template: "submit_range")]
    public async Task<IActionResult> SubmitRange([FromBody] SubmitGroupContributionPaymentCodeOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new SubmitGroupContributionPaymentCodeRequest
        {
            Ids = request.Ids,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpDelete(template: "delete_range")]
    public async Task<IActionResult> SoftDeleteRange([FromBody] SoftDeleteRangeGroupContributionPaymentCodeOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new SoftDeleteRangeGroupContributionPaymentCodeRequest
        {
            Ids = request.Ids,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }
}

