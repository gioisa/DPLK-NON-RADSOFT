using Microsoft.AspNetCore.Mvc;
using Radsoft.DPLK.Front.Core.Model;
using Radsoft.DPLK.Front.Core.Query;
using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class FundPositionController : BaseController<FundPositionController>
{
    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetFundPositionListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "update_individu")]
    public async Task<IActionResult> UpdateIndividu([FromBody] UpdateFundPositionOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UpdateFundPositionIndividuRequest
        {
            Id = request.Id,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpPost(template: "update_group_pic")]
    public async Task<IActionResult> UpdateGroupPic([FromBody] UpdateFundPositionOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UpdateFundPositionGroupPicRequest
        {
            Id = request.Id,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }

    [HttpPost(template: "update_group_member")]
    public async Task<IActionResult> UpdateGroupMember([FromBody] UpdateFundPositionOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UpdateFundPositionGroupMemberRequest
        {
            Id = request.Id,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }
}

