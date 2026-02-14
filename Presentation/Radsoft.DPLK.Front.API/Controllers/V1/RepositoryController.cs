using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.API.Controllers;

public partial class RepositoryController : BaseController<RepositoryController>
{
    [HttpPost(template: "upload")]
    public async Task<IActionResult> Upload([FromBody] RepositoryRequest request)
    {
        var upload_request = _Mapper.Map<UploadRepositoryRequest>(request);
        upload_request.UserAccountId = LoggedUser.User.UserAccountId;
        return Wrapper(await _Mediator.Send(upload_request), request);
    }
    
    [HttpDelete(template: "delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Wrapper(await _Mediator.Send(new DeleteRepositoryRequest
        {
            Id = id,
            UserAccountId = LoggedUser.User.UserAccountId
        }), new { id });
    }

    [AllowAnonymous]
    [HttpGet(template: "download/{id}")]
    public async Task<IActionResult> Download(Guid id)
    {
        var file = await _Mediator.Send(new DownloadRepositoryRequest() { Id = id });
        if (file.Succeeded)
        {
            return File(file.Data.File, file.Data.MimeType, file.Data.Filename);
        }
        else
            return this.StatusCode(file.Code, file.Message);
    }

    [HttpGet(template: "get/{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetRepositoryByIdRequest() { Id = id }), new { id });
    }

    [HttpGet(template: "get_byte/{id}")]
    public async Task<IActionResult> GetByteById(Guid id)
    {
        return Wrapper(await _Mediator.Send(new GetRepositoryByteByIdRequest() { Id = id }), new { id });
    }

    [HttpPost(template: "list")]
    public async Task<IActionResult> List([FromBody] ListRequest request)
    {
        var list_request = _Mapper.Map<GetRepositoryListRequest>(request);
        return Wrapper(await _Mediator.Send(list_request), request);
    }

    [HttpPost(template: "update_from_core")]
    public async Task<IActionResult> UpdateFromCore([FromBody] UpdateRepositoryOuterRequest request)
    {
        return Wrapper(await _Mediator.Send(new UpdateRepositoryRequest
        {
            Moduls = request.Moduls,
            CoreParticipantId = request.CoreParticipantId,
            ParticipantId = request.ParticipantId,
            ParticipantType = request.ParticipantType,
            IsPic = request.IsPic,
            UserAccountId = LoggedUser.User.UserAccountId
        }), request);
    }
}

