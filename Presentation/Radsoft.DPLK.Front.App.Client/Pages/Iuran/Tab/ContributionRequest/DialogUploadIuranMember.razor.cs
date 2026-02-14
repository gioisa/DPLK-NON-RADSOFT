using Microsoft.AspNetCore.Components.Forms;

namespace Radsoft.DPLK.Front.App.Client.Pages.Iuran.Tab.ContributionRequest;

public partial class DialogUploadIuranMember : ComponentBase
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
    private IJSRuntime _JS { get; set; }
    [Inject]
    private IGroupContributionService _GroupContributionService { get; set; }
    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    [Parameter]
    public bool IsTemp { get; set; }
    [Parameter]
    public Guid GroupContributionId { get; set; }
    [Parameter]
    public string ContributionTypeCode { get; set; }
    [Parameter]
    public string ContributionFeeTypeCode { get; set; }
    [Parameter]
    public decimal? ContributionFeeValue { get; set; }
    [Parameter]
    public decimal? RegistrationFee { get; set; }
    #endregion

    #region Field
    private bool _DialogIsLoading;
    private static string _DefaultClass = "relative rounded-lg border-2 border-dashed pa-4 mt-4 mud-width-full mud-height-full z-10 d-flex flex-column gap-1 justify-center";
    private string _DragClass = _DefaultClass;
    private FileModel _File = null;
    #endregion

    #region Method
    private async Task UploadFileChanged(InputFileChangeEventArgs e)
    {
        try
        {
            if (!e.File.Name.EndsWith(".xlsx"))
            {
                _Snackbar.ShowWarning("File Harus .xlsx!");
                return;
            }

            var buffers = new byte[e.File.Size];
            await using (var stream = e.File.OpenReadStream(e.File.Size))
            await using (var ms = new MemoryStream())
            {
                await stream.CopyToAsync(ms);
                buffers = ms.ToArray();
            }

            _File = new FileModel
            {
                Filename = e.File.Name,
                MimeType = e.File.ContentType,
                Base64 = Convert.ToBase64String(buffers)
            };

        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error While Processing File:: {ex.Message}");
        }
    }

    private void ClearFile()
    {
        _File = null;
        StateHasChanged();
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
        _DialogIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupContributionService.GetTemplateUploadIuranMember();
            if (res.Succeeded)
            {
                await _JS.DownloadFile(res.Data.Filename, res.Data.MimeType, res.Data.Base64);
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at DownloadTemplate File :: {res.GetErrorMessage()}");
            
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at DownloadTemplate :: {ex.Message}");
        }

        _DialogIsLoading = false;
        StateHasChanged();
    }

    private async Task Process()
    {
        if (_File == null)
        {
            _Snackbar.ShowWarning("File Belum Dilampirkan!");
            return;
        }

        if (!await _DialogService.Confirm())
            return;

        _DialogIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupContributionService.UploadIuranMember(new UploadMemberGroupContributionRequest
            {
                GroupContributionId = GroupContributionId,
                File = _File,
                IsTemp = IsTemp,
                ContributionTypeCode = ContributionTypeCode,
                ContributionFeeTypeCode = ContributionFeeTypeCode,
                ContributionFeeValue = ContributionFeeValue,
                RegistrationFee = RegistrationFee
            });

            if (res.Succeeded)
                _MudDialog.Close(DialogResult.Ok(res.Data.Members));
            else if (!res.Succeeded && res.Code == 406)
            {
                var messages = res.Data.ValidasiResults;
                messages = messages.Select(_ => $"<li>{_}</li>").ToList();
                var html = new MarkupString($@"
                        <div class=""d-flex flex-md-row flex-column gap-4 p-5"">
                            <div class=""d-flex justify-center"">
                                <svg class=""mud-icon-root mud-svg-icon text-white"" viewBox=""0 0 24 24"" style=""font-size: 4rem;background: #DC3545;border-radius: 50%;padding: 10px;"">
                                    {Icons.Material.Outlined.ErrorOutline}
                                </svg>
                            </div>
                            <div>
                                <p class=""fw-bold mb-1"">Perhatian</p>
                                <ul style=""margin-left: -14px; line-height: 2;list-style: disc !important;"">
                                    {(string.Join("", messages))}
                                </ul>
                            </div>
                        </div>
                    ");

                _ = _DialogService.ShowMessageBox("", html, yesText: null, options: DialogWidth.SM);
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Process :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Process :: {ex.Message}");
        }

        _DialogIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
