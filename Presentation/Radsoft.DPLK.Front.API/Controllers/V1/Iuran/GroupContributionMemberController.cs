using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class GroupContributionMemberController : BaseController<GroupContributionMemberController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetGroupContributionMemberByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupContributionMemberListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] GroupContributionMemberRequest request)
    {
        var add_request = _Mapper.Map<AddGroupContributionMemberRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] GroupContributionMemberRequest request)
    {
        var edit_request = _Mapper.Map<EditGroupContributionMemberRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteGroupContributionMemberRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    [HttpDelete(template: "delete_range")]
    public async Task<IActionResult> DeleteRange([FromBody] DeleteRangeGroupContributionMemberOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new DeleteRangeGroupContributionMemberRequest
        {
            GroupContributionId = request.GroupContributionId,
            Ids = request.Ids,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }
}

