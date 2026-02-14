using Microsoft.AspNetCore.Components.Forms;

namespace Radsoft.DPLK.Front.App.Client.Pages.InvestmentTransfer.Component;

public partial class UploadDokumen : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await GetReferenceFile();
        }

        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Parameter]
    public Guid InvestmentTransferId { get; set; }
    
    [Inject]
    private IRepositoryService _RepositoryService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IJSRuntime _Js { get; set; }
    #endregion

    #region Field
    private List<FileModel> _Items = [];
    #endregion

    #region Method
    private async Task GetReferenceFile()
    {
        try
        {
            _Items.AddRange(
                [
                    new FileModel
                    {
                        No = 1,
                        Kode = "INV_TRF_FORMULIR_KLAIM",
                        Title = "Formulir Pengalihan Paket Investasi",
                        Description = "Format dalam bentuk scan pdf",
                        IsMandatory = true,
                        Size = 2097152, // 2MB
                        AcceptTypes = [".pdf"]
                    },
                    new FileModel
                    {
                        No = 2,
                        Kode = "INV_TRF_KARTU_PESERTA",
                        Title = "Kartu Peserta (Asli)",
                        Description = "Format dalam bentuk scan pdf",
                        IsMandatory = true,
                        Size = 2097152, // 2MB
                        AcceptTypes = [".pdf"]
                    },
                    new FileModel
                    {
                        No = 3,
                        Kode = "INV_TRF_SALINAN_KTP",
                        Title = "Kartu Identitas (KTP, Pasport, atau SIM)",
                        Description = "Format dalam bentuk scan pdf",
                        IsMandatory = true,
                        Size = 2097152, // 2MB
                        AcceptTypes = [".pdf"]
                    },
                    new FileModel
                    {
                        No = 4,
                        Kode = "INV_TRF_SALINAN_KK",
                        Title = "Salinan Kartu Keluarga",
                        Description = "Format dalam bentuk scan pdf",
                        IsMandatory = true,
                        Size = 2097152, // 2MB
                        AcceptTypes = [".pdf"]
                    },
                    new FileModel
                    {
                        No = 5,
                        Kode = "INV_TRF_SALINAN_NOREK",
                        Title = "Salinan Nomor Rekening",
                        Description = "Format dalam bentuk scan pdf",
                        IsMandatory = true,
                        Size = 2097152, // 2MB
                        AcceptTypes = [".pdf"]
                    },
                    new FileModel
                    {
                        No = 6,
                        Kode = "INV_TRF_SALINAN_NPWP",
                        Title = "Salinan Nomor NPWP",
                        Description = "Format dalam bentuk scan pdf",
                        IsMandatory = true,
                        Size = 2097152, // 2MB
                        AcceptTypes = [".pdf"]
                    },
                    new FileModel
                    {
                        No = 7,
                        Kode = "INV_TRF_SK_PEMBERI_KERJA",
                        Title = "SK Pemberi Kerja",
                        Description = "Format dalam bentuk scan pdf",
                        IsMandatory = true,
                        Size = 2097152, // 2MB
                        AcceptTypes = [".pdf"]
                    },
                ]);
            
            if (InvestmentTransferId != Guid.Empty)
            {
                await GetFiles(_Items.Select(a => a.Kode).ToList());
            }
            
            StateHasChanged();
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetReferenceFile :: {ex.Message}");
        }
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
                    new FilterRequest("code", InvestmentTransferId.ToString()),
                    new FilterRequest("moduls", System.Text.Json.JsonSerializer.Serialize(moduls))
                ],
                Sort = new SortRequest("id", SortTypeEnum.ASC)
            };

            var res = await _RepositoryService.List(param);
            if (res.Succeeded)
            {
                foreach (var item in res.List)
                {
                    var obj = _Items.Where(_ => _.Kode == item.Modul).FirstOrDefault();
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
            _Snackbar.ShowError($"Something went wrong at GetFiles :: {ex.Message}");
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

            var ext = System.IO.Path.GetExtension(e.File.Name).ToLower();
            if (!m.AcceptTypes.Contains(ext))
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
                Code = InvestmentTransferId.ToString(),
                Description = m.Title,
                File = new FileModel
                {
                    Filename = e.File.Name,
                    Base64 = Convert.ToBase64String(buffers),
                    MimeType = e.File.ContentType ?? "application/pdf"
                },
                Replace = true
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
            _Snackbar.ShowError($"Something went wrong at DeleteFile :: {ex.Message}");
        }

        m.IsLoading = false;
        StateHasChanged();
    }

    public bool IsAllMandatoryUploaded()
    {
        var mandatoryFiles = _Items.Where(x => x.IsMandatory).ToList();
        return mandatoryFiles.All(x => x.IsUploaded);
    }

    public List<string> GetMissingMandatoryDocuments()
    {
        return _Items
            .Where(x => x.IsMandatory && !x.IsUploaded)
            .Select(x => x.Title)
            .ToList();
    }
    #endregion
}
