using Microsoft.AspNetCore.Mvc;
using Radsoft.DPLK.Front.Core.Model;
using Radsoft.DPLK.Front.Core.Query;
using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class ContributionHistoryController : BaseController<ContributionHistoryController>
{
    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetContributionHistoryListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "update_individu")]
    public async Task<IActionResult> UpdateIndividu([FromBody] UpdateContributionHistoryOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UpdateContributionHistoryIndividuRequest
        {
            Id = request.Id,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpPost(template: "update_group_pic")]
    public async Task<IActionResult> UpdateGroupPic([FromBody] UpdateContributionHistoryOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UpdateContributionHistoryGroupPicRequest
        {
            Id = request.Id,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpPost(template: "update_group_member")]
    public async Task<IActionResult> UpdateGroupMember([FromBody] UpdateContributionHistoryOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UpdateContributionHistoryGroupMemberRequest
        {
            Id = request.Id,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpPost(template: "report_pdf")]
    public async Task<IActionResult> ReportPdf([FromBody] GetContributionHistoryReportRequest request)
    {
        return Wrapper(await _Mediator.Send(request), request);
    }
}

