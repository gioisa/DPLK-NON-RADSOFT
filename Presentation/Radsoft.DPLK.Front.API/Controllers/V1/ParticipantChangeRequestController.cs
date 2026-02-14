using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class ParticipantChangeRequestController : BaseController<ParticipantChangeRequestController>
{
    [HttpGet(template: "get_data_change/{id}")]
    public async Task<IActionResult> GetDataChange(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetDataChangeParticipantChangeRequestRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetParticipantChangeRequestListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "submit")]
    public async Task<IActionResult> Submit([FromBody] SubmitParticipantChangeRequestOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new SubmitParticipantChangeRequestRequest
        {
            ParticipantId = request.ParticipantId,
            CoreParticipantId = request.CoreParticipantId,
            ParticipantType = request.ParticipantType,
            DataChange = request.DataChange,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpPost(template: "approval")]
    public async Task<IActionResult> Approval([FromBody] ApprovalParticipantChangeRequestOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new ApprovalParticipantChangeRequestRequest
        {
            Id = request.Id,
            IsApprove = request.IsApprove,
            NotesApproval = request.NotesApproval,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }
}

