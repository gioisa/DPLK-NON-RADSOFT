using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class Pph21ProgressiveRateController : BaseController<Pph21ProgressiveRateController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetPph21ProgressiveRateByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetPph21ProgressiveRateListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] Pph21ProgressiveRateRequest request)
    {
        var add_request = _Mapper.Map<AddPph21ProgressiveRateRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] Pph21ProgressiveRateRequest request)
    {
        var edit_request = _Mapper.Map<EditPph21ProgressiveRateRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeletePph21ProgressiveRateRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    
}

