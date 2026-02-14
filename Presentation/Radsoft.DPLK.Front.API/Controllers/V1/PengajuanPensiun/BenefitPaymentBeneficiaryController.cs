using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class BenefitPaymentBeneficiaryController : BaseController<BenefitPaymentBeneficiaryController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetBenefitPaymentBeneficiaryByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetBenefitPaymentBeneficiaryListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] BenefitPaymentBeneficiaryRequest request)
    {
        var add_request = _Mapper.Map<AddBenefitPaymentBeneficiaryRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] BenefitPaymentBeneficiaryRequest request)
    {
        var edit_request = _Mapper.Map<EditBenefitPaymentBeneficiaryRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteBenefitPaymentBeneficiaryRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    [HttpPost(template: "accumulated_contributions")]
    public async Task<IActionResult> AccumulatedContirbutions([FromBody] GetAccumulatedContributionsRequest request)
    {
        return Wrapper(await _Mediator.Send(request), request);
    }
}

