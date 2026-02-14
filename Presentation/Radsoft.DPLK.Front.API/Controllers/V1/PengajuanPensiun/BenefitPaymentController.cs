using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class BenefitPaymentController : BaseController<BenefitPaymentController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetBenefitPaymentByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetBenefitPaymentListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] BenefitPaymentRequest request)
    {
        var add_request = _Mapper.Map<AddBenefitPaymentRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] BenefitPaymentRequest request)
    {
        var edit_request = _Mapper.Map<EditBenefitPaymentRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteBenefitPaymentRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    [HttpGet(template: "get/{participantId}/{participantType}")]
    public async Task<IActionResult> GetByParticipant(long participangId, string participantType)
    {
        return Wrapper(await _Mediator.Send(new GetBenefitPaymentByParticipantRequest { ParticipantId = participangId, ParticipantType = participantType }), new { participangId });
    }

    [HttpGet(template: "count/{participantId}")]
    public async Task<IActionResult> Count(long participantId)
    {
        return Wrapper(await _Mediator.Send(new CountBenefitPaymentByParticipantRequest { ParticipantId = participantId }), new { participantId });
    }

    [HttpPost(template: "submit")]
    public async Task<IActionResult> Submit([FromBody] SubmitPaymentOuterRequest request)
    {
        var req = new SubmitPaymentInnerRequest
        {
            IdBenefitPayment = request.IdBenefitPayment,
            Attachment = request.Attachment,
            LoggedUser = LoggedUser.User
        };
        return Wrapper(await _Mediator.Send(req), request);
    }
}

