using Microsoft.AspNetCore.Components.Forms;

namespace Radsoft.DPLK.Front.App.Client.Pages.Registration.Component;

public partial class FormUploadDokumen : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && _Parent.ParticipantId != Guid.Empty)
        {
            _ = GetFiles();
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
    [CascadingParameter]
    private Index _Parent { get; set; }
    #endregion

    #region Field Element

    #endregion

    #region Field
    private List<FileViewModel> _Items =
    [
        new FileViewModel(1, ParticipantKelengkapanDokumen.Participant_Formulir_Pendaftaran.ToString(), "Formulir Pendaftaran", "Formulir pendaftaran sudah ditandatangani oleh peserta. Format dalam bentuk scan .pdf", true, [".pdf"], 2097152),
        new FileViewModel(2, ParticipantKelengkapanDokumen.Participant_Salinan_KTP.ToString(), "Kartu Identitas (KTP, PASPOR atau SIM)", "Format dalam bentuk .pdf atau .jpg", true, [".pdf", ".jpg", ".jpeg"], 2097152),
        new FileViewModel(3, ParticipantKelengkapanDokumen.Participant_Salinan_Kartu_Keluarga.ToString(), "Kartu Keluarga", "Format dalam bentuk scan .pdf", true, [".pdf"], 2097152),
        new FileViewModel(4, ParticipantKelengkapanDokumen.Participant_Buku_Tabungan.ToString(), "Buku Tabungan", "Scan buku tabungan, minimal 3 halaman histori transaksi terakhir. Format dalam bentuk scan .pdf", true, [".pdf"], 2097152),
        new FileViewModel(5, ParticipantKelengkapanDokumen.Participant_Salinan_NPWP.ToString(), "Kartu NPWP", "Format dalam bentuk .pdf atau .jpg", true, [".pdf", ".jpg", ".jpeg"], 2097152)
    ];
    #endregion

    #region Method
    private async Task GetFiles()
    {
        _Parent.ShowLoading(true);

        try
        {
            var param = new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new FilterRequest("code", _Parent.ParticipantId.ToString()),
                    new FilterRequest("moduls", JsonSerializer.Serialize(Enum.GetNames<ParticipantKelengkapanDokumen>()))
                ],
                Sort = new SortRequest("modul", SortTypeEnum.ASC)
            };

            var res = await _RepositoryService.List(param);
            if (res.Succeeded)
            {
                if (res.List.Count > 0)
                {
                    foreach (var item in _Items)
                    {
                        item.Items = [.. res.List
                            .Where(a => a.Modul == item.Kode)
                            .Select(a => new FileViewModel
                            {
                                Id = a.Id,
                                Kode = a.Modul,
                                Filename = a.FileName,
                                IsUploaded = true
                            })];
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

        _Parent.ShowLoading(false);
    }

    private async Task UploadFileChanged(InputFileChangeEventArgs e, FileViewModel m)
    {
        try
        {
            var fileOverSizeLimit = e.GetMultipleFiles(e.FileCount).Where(d => d.Size > m.Size).ToList();
            if (fileOverSizeLimit.Any())
            {
                string html = "<p>Berikut Adalah File Yang Ukurannya Tidak Boleh Lebih Besar Dari 2MB.</p> <ul style='list-style: initial !important;'>";
                html += string.Join("", fileOverSizeLimit.Select(_ => $"<li>{_.Name}</li>").ToList());
                html += "</ul>";
                await _DialogService.ShowMessageBox("", new MarkupString($@"
                        <div class=""d-flex flex-row gap-5 p-5"">
                            <div>
                                <svg class=""mud-icon-root mud-svg-icon text-white"" viewBox=""0 0 24 24"" style=""font-size: 4rem;background: #DC3545;border-radius: 50%;padding: 10px;"">
                                    {Icons.Material.Outlined.ErrorOutline}
                                </svg>
                            </div>
                            <div>
                                <p class=""fw-bold mb-1"">Perhatian</p>
                                {html}
                            </div>
                        </div>
                    "), yesText: null, options: DialogWidth.SM);
                return;
            }

            var files = e.GetMultipleFiles(e.FileCount);
            var exts = files.Select(_ => Path.GetExtension(_.Name.ToLower())).ToList();

            if (exts.Any(_ => !m.AcceptTypes.Contains(_)))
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
                return;
            }

            foreach (var file in files)
            {
                var buffers = new byte[file.Size];
                await using (var stream = file.OpenReadStream(file.Size))
                await using (var ms = new MemoryStream())
                {
                    await stream.CopyToAsync(ms);
                    buffers = ms.ToArray();
                }

                m.Items.Add(new FileViewModel
                {
                    Kode = m.Kode,
                    Filename = file.Name,
                    MimeType = file.ContentType,
                    Base64 = Convert.ToBase64String(buffers)
                });
            }

            foreach (var item in m.Items)
            {
                if (!item.IsUploaded)
                    _ = UploadFileItem(item);
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at UploadFileChanged :: {ex.Message}");
        }
    }

    private async Task UploadFileItem(FileViewModel m)
    {
        m.IsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _RepositoryService.Upload(new RepositoryRequest
            {
                Code = _Parent.ParticipantId.ToString(),
                Modul = m.Kode,
                Description = m.Title,
                Replace = false,
                File = new FileModel
                {
                    Filename = m.Filename,
                    Base64 = m.Base64
                }
            });

            if (res.Succeeded)
            {
                m.Id = res.Data;
                m.IsUploaded = true;
                m.Filename = m.Filename;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch
        {
            m.IsUploaded = false;
        }

        m.IsLoading = false;
        StateHasChanged();
    }

    private async Task PreviewFile(FileViewModel m)
    {
        m.IsLoading = true;
        StateHasChanged();

        try
        {
            if (m.IsUploaded)
            {
                var res = await _RepositoryService.Get(m.Id);
                if (res.Succeeded)
                    await _Js.PreviewFile(res.Data.Filename, res.Data.MimeType, res.Data.Base64);
                else
                    _Snackbar.ShowError($"Something went wrong while request at PreviewFile :: {res.GetErrorMessage()}");
            }
            else
                await _Js.PreviewFile(m.Filename, m.MimeType, m.Base64);
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at PreviewFile :: {ex.Message}");
        }

        m.IsLoading = false;
        StateHasChanged();
    }

    private async Task DeleteFile(FileViewModel p, FileViewModel m)
    {
        if (!await _DialogService.Confirm())
            return;

        m.IsLoading = true;
        StateHasChanged();

        try
        {
            if (m.IsUploaded)
            {
                var res = await _RepositoryService.Delete(m.Id);
                if (res.Succeeded)
                    p.Items.Remove(m);
                else
                    _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
            }
            else
                p.Items.Remove(m);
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
        var messages = _Items
            .Where(a => a.IsMandatory && a.Items.Count == 0)
            .Select(a => a.Title)
            .ToList();
        if (messages.Count > 0)
        {
            messages = [.. messages.Select(a => $"<li>File {a} Belum Diupload.</li>")];
            await _DialogService.ShowError(message: $@"<ul style=""margin-left: 14px; line-height: 2;list-style: disc !important;"">{(string.Join("", messages))}</ul>");
            return result;
        }

        _Parent.ShowLoading(true);

        await Task.Delay(250);

        _Parent.ShowLoading(false);

        result.OK();
        return result;
    }
    #endregion
}
