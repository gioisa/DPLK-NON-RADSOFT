
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;

namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Profile.Component;

public partial class MemberUpload : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {

        }

        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IJSRuntime _Js { get; set; }
    [Inject]
    private IRepositoryService _RepositoryService { get; set; }
    [Inject]
    private IGroupParticipantService _GroupParticipantService { get; set; }
    [CascadingParameter]
    private Index _Parent { get; set; }
    [Parameter]
    public EventCallback CallbackSubmit { get; set; }
    #endregion

    #region Field
    private static string _DefaultClass = "relative rounded-lg border-2 border-dashed pa-4 mt-4 mud-width-full mud-height-full z-10 d-flex flex-column gap-1 justify-center";
    private string _DragClass = _DefaultClass;
    #endregion

    #region Method
    private async Task UploadFileChanged(InputFileChangeEventArgs e)
    {
        if (!e.File.Name.EndsWith(".xlsx"))
        {
            _Snackbar.ShowWarning("File Harus .xlsx!");
            return;
        }

        if (!await _DialogService.Confirm())
            return;

        _Parent._MainContent.ShowLoading(true);

        try
        {
            var buffers = new byte[e.File.Size];
            await using (var stream = e.File.OpenReadStream(e.File.Size))
            await using (var ms = new MemoryStream())
            {
                await stream.CopyToAsync(ms);
                buffers = ms.ToArray();
            }

            var res = await _GroupParticipantService.MemberUpload(new UploadGroupParticipantMemberRequest
            {
                GroupParticipantId = _Parent._MainContent._LoggedUser.GroupParticipantId,
                CoreGroupParticipantId = _Parent._MainContent._LoggedUser.CoreGroupParticipantId,
                File = new FileByteModel
                {
                    Filename = e.File.Name,
                    MimeType = e.File.ContentType,
                    File = buffers
                }
            });

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Proses Berhasil");
                await CallbackSubmit.InvokeAsync();
            }
            else if (!res.Succeeded && res.Code == 406)
            {
                var messages = res.Data.ValidasiResults;
                messages = messages.Select(_ => $"<li>{_}</li>").ToList();
                _ = _DialogService.ShowError(message: $@"<ul style=""margin-left: 14px; line-height: 2;list-style: disc !important;"">{(string.Join("", messages))}</ul>");
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Process :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error While Processing File:: {ex.Message}");
        }

        _Parent._MainContent.ShowLoading(false);
    }

    private void SetDragClass()
    {
        _DragClass = $"{_DefaultClass} mud-border-primary";
        StateHasChanged();
    }

    private void ClearDragClass()
    {
        _DragClass = _DefaultClass;
        StateHasChanged();
    }

    private async Task DownloadTemplate()
    {
        _Parent._MainContent.ShowLoading(true);
        
        try
        {
            var res = await _RepositoryService.List(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("code", "GroupParticipantMember_TemplateUpload"),
                    new FilterRequest("modul", "GroupParticipantMember_TemplateUpload")
                ],
                Sort = new SortRequest("id", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                var obj = res.List.FirstOrDefault();
                if (obj != null)
                {
                    var resFile = await _RepositoryService.Get(obj.Id);
                    if (resFile.Succeeded)
                        await _Js.DownloadFile(resFile.Data.Filename, resFile.Data.MimeType, resFile.Data.Base64);
                    else
                        _Snackbar.ShowError($"Something went wrong while request at DownloadTemplate File :: {resFile.GetErrorMessage()}");
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at DownloadTemplate :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at DownloadTemplate :: {ex.Message}");
        }

        _Parent._MainContent.ShowLoading(false);
    }
    #endregion
}
