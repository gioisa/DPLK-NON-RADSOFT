using Microsoft.AspNetCore.Components.Forms;
using Radsoft.DPLK.Front.App.Client.Services.PengajuanPensiun;

namespace Radsoft.DPLK.Front.App.Client.Pages.PengajuanPensiun.Component;

public partial class FormUploadDokumen : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            StateHasChanged();

            _ = GetReferenceFile();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private NavigationManager _NavManager { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IDocumentPaymentService _DocumentPaymentService { get; set; }
    [Inject]
    private IRepositoryService _RepositoryService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IJSRuntime _Js { get; set; }
    [CascadingParameter]
    private Form _form { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;

    private List<FileModel> _Items = [];
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;

    #endregion

    #region Method
    private async Task GetReferenceFile()
    {
        _form.SetLoading(true);

        try
        {

            var res = await _DocumentPaymentService.List(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("coreproductid", $"{_LoggedUser.CoreProductId}"),
                        new FilterRequest("mastervaluecode", _form.CodePensionBenefitType)
                ],
                Sort = new SortRequest("sort", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                _Items = res.List.Select(a => new FileModel
                {
                    No = a.Sort,
                    Kode = a.Code,
                    Title = a.Title,
                    Description = a.Description,
                    IsMandatory = a.IsMandatory,
                    Size = a.FileMaxSize,
                    AcceptTypes = JsonSerializer.Deserialize<List<string>>(a.FileExtension)
                }).ToList();

                await GetFiles(res.List.Select(_ => _.Code).ToList());

                _form.FIleBeneficaryList = _Items;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetReferenceFile :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetReferenceFile :: {ex.Message}");
        }

        _form.SetLoading(false);
    }

    private async Task GetFiles(List<string> moduls)
    {
        try
        {
            var param = new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("code", _form.IdBenefitPayment.ToString()),
                        new FilterRequest("moduls", JsonSerializer.Serialize(moduls))
                ],
                Sort = new SortRequest("id", SortTypeEnum.ASC)
            };

            var res = await _RepositoryService.List(param);

            if (res.Succeeded)
            {
                foreach (var item in res.List)
                {
                    var obj = _Items.Where(a => a.Kode == item.Modul).FirstOrDefault();
                    if (obj != null)
                    {
                        obj.Id = item.Id;
                        obj.Filename = item.FileName;
                        obj.IsUploaded = true;
                    }
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetReferenceFile :: {ex.Message}");
        }
    }
    private async Task UploadFile(InputFileChangeEventArgs e, FileModel m)
    {
        m.IsLoading = true;
        StateHasChanged();

        try
        {
            if (e.File.Size > m.Size)
            {
                var size = m.Size / 1024 / 1024;
                await _DialogService.ShowMessageBox("", new MarkupString($@"
                        <div class=""d-flex flex-row gap-5 p-5"">
                            <div>
                                <svg class=""mud-icon-root mud-svg-icon text-white"" viewBox=""0 0 24 24"" style=""font-size: 4rem;background: #DC3545;border-radius: 50%;padding: 10px;"">
                                    {Icons.Material.Outlined.ErrorOutline}
                                </svg>
                            </div>
                            <div>
                                <p class=""fw-bold mb-1"">Perhatian</p>
                                <p>Ukuran File Tidak Boleh Lebih Dari {size}MB.</p>
                            </div>
                        </div>
                    "), yesText: null, options: DialogWidth.SM);
                m.IsLoading = false;
                StateHasChanged();
                return;
            }


            var ext = StaticMethod.GetExtension(e.File.Name);
            if (!m.AcceptTypes.Contains(ext.ToLower()))
            {
                await _DialogService.ShowMessageBox("", new MarkupString($@"
                        <div class=""d-flex flex-row gap-5 p-5"">
                            <div>
                                <svg class=""mud-icon-root mud-svg-icon text-white"" viewBox=""0 0 24 24"" style=""font-size: 4rem;background: #DC3545;border-radius: 50%;padding: 10px;"">
                                    {Icons.Material.Outlined.ErrorOutline}
                                </svg>
                            </div>
                            <div>
                                <p class=""fw-bold mb-1"">Perhatian</p>
                                <p>Format file yang harus diupload adalah {m.GetAcceptType()}</p>
                            </div>
                        </div>
                    "), yesText: null, options: DialogWidth.SM);
                m.IsLoading = false;
                StateHasChanged();
                return;
            }



            var buffers = new byte[e.File.Size];
            await using (var stream = e.File.OpenReadStream(e.File.Size))
            await using (var ms = new MemoryStream())
            {
                await stream.CopyToAsync(ms);
                buffers = ms.ToArray();
            }

            var res = await _RepositoryService.Upload(new RepositoryRequest
            {
                Modul = m.Kode,
                Code = _form.IdBenefitPayment.Value.ToString(),
                Description = m.Title,
                File = new FileModel
                {
                    Filename = e.File.Name,
                    Base64 = Convert.ToBase64String(buffers)
                }
            });

            if (res.Succeeded)
            {
                m.Id = res.Data;
                m.IsUploaded = true;
                m.Filename = e.File.Name;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at UploadFile :: {ex.Message}");
        }

        m.IsLoading = false;
        StateHasChanged();
    }

    private async Task PreviewFile(FileModel m)
    {
        m.IsLoading = true;
        StateHasChanged();

        try
        {

            var res = await _RepositoryService.Get(m.Id.Value);
            if (res.Succeeded)
                await _Js.PreviewFile(res.Data.Filename, res.Data.MimeType, res.Data.Base64);
            else
                _Snackbar.ShowError($"Something went wrong while request at PreviewFile :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at PreviewFile :: {ex.Message}");
        }

        m.IsLoading = false;
        StateHasChanged();
    }

    private async Task DeleteFile(FileModel m)
    {
        if (!await _DialogService.Confirm())
            return;

        m.IsLoading = true;
        StateHasChanged();

        try
        {

            var res = await _RepositoryService.Delete(m.Id.Value);
            if (res.Succeeded)
            {
                m.Id = Guid.Empty;
                m.IsUploaded = false;
                m.Filename = string.Empty;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at UploadFile :: {ex.Message}");
        }

        m.IsLoading = false;
        StateHasChanged();
    }

    public async Task<StatusResponse> Save()
    {
        var result = new StatusResponse();

        if (_Items.Any(a => a.IsMandatory && !a.IsUploaded))
        {
            await _DialogService.ShowMessageBox("", new MarkupString($@"
                    <div class=""d-flex flex-row gap-5 p-5"">
                        <div>
                            <svg class=""mud-icon-root mud-svg-icon text-white"" viewBox=""0 0 24 24"" style=""font-size: 4rem;background: #DC3545;border-radius: 50%;padding: 10px;"">
                                {Icons.Material.Outlined.ErrorOutline}
                            </svg>
                        </div>
                        <div>
                            <p class=""fw-bold mb-1"">Perhatian</p>
                            <p>Ada Beberapa File Yang Belum Diupload.</p>
                        </div>
                    </div>
                "), yesText: null, options: DialogWidth.SM);
            return result;
        }

        _form.SetLoading(true);

        await Task.Delay(250);

        _form.SetLoading(false);

        result.OK();
        return result;
    }
    #endregion
}
