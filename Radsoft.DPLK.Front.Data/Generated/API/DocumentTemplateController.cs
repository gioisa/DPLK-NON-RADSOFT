using Microsoft.AspNetCore.Mvc;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class DocumentTemplateController : BaseController<DocumentTemplateController>
{
    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetDocumentTemplateByIdRequest { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetDocumentTemplateListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "add")]
    public async Task<IActionResult> Add([FromBody] DocumentTemplateRequest request)
    {
        var add_request = _Mapper.Map<AddDocumentTemplateRequest>(request);
        add_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(add_request), request);
    }

    [HttpPut(template: "edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, [FromBody] DocumentTemplateRequest request)
    {
        var edit_request = _Mapper.Map<EditDocumentTemplateRequest>(request);
        edit_request.Id = id;
        edit_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(edit_request), new { id, request });
    }

    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteDocumentTemplateRequest { Id = id, UserAccountId = LoggedUser.User.UserAccountId }), new { id });
    }

    
    [HttpPut(template: "active/{id}/{value}")]
    public async Task<IActionResult> Active(Guid id, bool value)
    {
        return Wrapper(await _Mediator.Send(new ActiveDocumentTemplateRequest { Id = id, Active = value, UserAccountId = LoggedUser.User.UserAccountId }), new { id, value });
    }
    
}

