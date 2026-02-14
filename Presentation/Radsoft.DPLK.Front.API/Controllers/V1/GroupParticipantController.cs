using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public class GroupParticipantController : BaseController<GroupParticipantController>
{
    [HttpGet(template: "detail/{id}")]
    public async Task<IActionResult> Detail(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetGroupParticipantDetailRequest { Id = id }), new { id });
    }

    [HttpGet(template: "get_mini_info/{groupParticipantId}")]
    public async Task<IActionResult> GetMiniInfo(long groupParticipantId)
    {
        return Wrapper(await _Mediator.Send(new GetGroupParticipantMiniInfoRequest
        {
            GroupParticipantId = groupParticipantId
        }), new
        {
            GroupParticipantId = groupParticipantId
        });
    }

    #region Member
    [HttpGet(template: "Member/get_mini_info/{groupParticipantId}/{groupParticipantMemberId}")]
    public async Task<IActionResult> GetMiniInfo(long groupParticipantId, long groupParticipantMemberId)
    {
        return Wrapper(await _Mediator.Send(new GetGroupParticipantMemberMiniInfoRequest
        {
            GroupParticipantId = groupParticipantId,
            GroupParticipantMemberId = groupParticipantMemberId
        }), new
        {
            GroupParticipantId = groupParticipantId,
            GroupParticipantMemberId = groupParticipantMemberId
        });
    }

    [HttpPost(template: "Member/list")]
    public async Task<IActionResult> MemberList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantMemberListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpGet(template: "Member/detail/{id}")]
    public async Task<IActionResult> MemberDetail(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetGroupParticipantMemberByIdRequest
        {
            Id = id
        }), new
        {
            Id = id
        });
    }

    [HttpPost(template: "Member/beneficiary_list")]
    public async Task<IActionResult> MemberBeneficiaryList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantMemberBeneficiaryListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "Member/risk_profile_list")]
    public async Task<IActionResult> MemberRiskProfileList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantMemberRiskProfileListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "Member/add")]
    public async Task<IActionResult> MemberAdd([FromBody] GroupParticipantMemberRequest request)
    {
        var req = _Mapper.Map<AddGroupParticipantMemberRequest>(request);
        req.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(req), request);
    }

    [HttpPut(template: "Member/edit/{id}")]
    public async Task<IActionResult> MemberAdd(Guid id, [FromBody] GroupParticipantMemberRequest request)
    {
        var req = _Mapper.Map<EditGroupParticipantMemberRequest>(request);
        req.Id = id;
        req.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(req), request);
    }

    [HttpPost(template: "Member/upload")]
    public async Task<IActionResult> MemberUpload([FromBody] UploadGroupParticipantMemberOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UploadGroupParticipantMemberRequest
        {
            GroupParticipantId = request.GroupParticipantId,
            CoreGroupParticipantId = request.CoreGroupParticipantId,
            File = request.File,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }
    #endregion


    [HttpPost(template: "Bod/list")]
    public async Task<IActionResult> BodList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantBodListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "Shareholder/list")]
    public async Task<IActionResult> ShareholderList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantShareholderListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "Beneficiary/list")]
    public async Task<IActionResult> BeneficiaryList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantBeneficiaryListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "Pic/list")]
    public async Task<IActionResult> PicList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantPicListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "Investment/list")]
    public async Task<IActionResult> InvestmentList([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetGroupParticipantInvestmentListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }
}
