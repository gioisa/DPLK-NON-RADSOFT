using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class GroupParticipantPicController : BaseController<GroupParticipantPicController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetGroupParticipantPicByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantPicListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] GroupParticipantPicRequest request)
    {
        var add_request = _Mapper.Map<AddGroupParticipantPicRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] GroupParticipantPicRequest request)
    {
        var edit_request = _Mapper.Map<EditGroupParticipantPicRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteGroupParticipantPicRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    
}

