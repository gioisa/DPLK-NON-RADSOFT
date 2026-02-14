using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Radsoft.DPLK.Front.Core.PenetapanArahanInvestasi.MappingFundMember.Command;
using Radsoft.DPLK.Front.Core.PenetapanArahanInvestasi.MappingFundMember.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class MappingFundMemberController : BaseController<MappingFundMemberController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetMappingFundMemberByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetMappingFundMemberListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] MappingFundMemberRequest request)
    {
        var add_request = _Mapper.Map<AddMappingFundMemberRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] MappingFundMemberRequest request)
    {
        var edit_request = _Mapper.Map<EditMappingFundMemberRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteMappingFundMemberRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    [HttpPost(template: "verification")]
    public async Task<IActionResult> Verification([FromBody] MappingFundMemberVerificationRequest request)
    {
        return Wrapper(await _Mediator.Send(new VerificationMappingFundMemberRequest { 
            MappingFundMemberId = request.MappingFundMemberId,
            Status = request.Status }
        ));
    }


}

