using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class InvestmentTransferController : BaseController<InvestmentTransferController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetInvestmentTransferByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetInvestmentTransferListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] InvestmentTransferRequest request)
    {
        var add_request = _Mapper.Map<AddInvestmentTransferRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] InvestmentTransferRequest request)
    {
        var edit_request = _Mapper.Map<EditInvestmentTransferRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteInvestmentTransferRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    [HttpPost(template: "submit/{id}")]
    public async Task<IActionResult> Submit(Guid id)
    {
        return Wrapper(await _Mediator.Send(new SubmitInvestmentTransferRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }
}

