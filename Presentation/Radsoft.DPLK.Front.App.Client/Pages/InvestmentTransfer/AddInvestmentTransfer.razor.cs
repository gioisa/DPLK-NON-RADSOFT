using Radsoft.DPLK.Front.App.Client.Pages.InvestmentTransfer.Component;

namespace Radsoft.DPLK.Front.App.Client.Pages.InvestmentTransfer;

public partial class AddInvestmentTransfer : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            SetName();
            
            // Cek apakah ada Id dari route (edit mode) atau cek draft terbaru
            if (Id.HasValue && Id.Value != Guid.Empty)
            {
                // Edit mode: load data berdasarkan Id
                await LoadDraftData(Id.Value);
            }
            else
            {
                // Add mode: cek draft terbaru
                await CheckLatestDraft();
            }
            
            StateHasChanged();
        }
        else
        {
            // Setelah render cycle berikutnya, cek apakah ada pending draft data
            // Ini untuk kasus jika LoadDraftData dipanggil sebelum component ready
            if (_PendingDraftData != null && _PendingDraftItems != null && _InformasiPribadi != null)
            {
                var draftData = _PendingDraftData;
                var draftItems = _PendingDraftItems;
                _PendingDraftData = null;
                _PendingDraftItems = null;
                await _InformasiPribadi.LoadFromDraft(draftData, draftItems);
            }
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Parameter]
    public Guid? Id { get; set; }
    
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private NavigationManager Nav { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IInvestmentTransferService _InvestmentTransferService { get; set; }
    [Inject]
    private IInvestmentTransferItemService _InvestmentTransferItemService { get; set; }
    [Inject]
    private IRepositoryService _RepositoryService { get; set; }
    #endregion

    #region Element
    private InformasiPribadi _InformasiPribadi;
    private UploadDokumen _UploadDokumen;
    private Konfirmasi _Konfirmasi;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;
    private string _ActiveTabName = "";

    private bool _IsMemberMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic;
    private bool _IsCompanyMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic;
    private bool _IsIndividuMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Individu;

    private int _ActiveTabIndex = 0;
    private bool _IsTab1Saved = false; // Informasi Pribadi
    private bool _IsTab2Saved = false; // Upload Dokumen
    private Guid _InvestmentTransferId = Guid.Empty; // ID setelah save di tab 1
    private bool _IsDraftMode = false; // Indikator apakah sedang melanjutkan draft
    private bool _IsLoadingDraft = false; // Indikator sedang load draft
    private bool _IsSaving = false; // Indikator sedang save data
    private InvestmentTransferResponse _PendingDraftData = null; // Data draft yang menunggu component ready
    private List<InvestmentTransferItemResponse> _PendingDraftItems = null; // Items draft yang menunggu component ready
    #endregion

    #region Method
    private void SetName()
    {
        if (_IsMemberMode)
        {
            _ActiveTabName = "Member";
        }
        else if (_IsCompanyMode)
        {
            _ActiveTabName = "Perusahaan";
        }
        else if (_IsIndividuMode)
        {
            _ActiveTabName = _LoggedUser.ParticipantName;
        }
    }

    private void NavigateBack()
    {
        Nav.NavigateTo("/InvestmentTransfer");
    }

    private async Task CheckLatestDraft()
    {
        if (_LoggedUser == null || _LoggedUser.CoreParticipantId <= 0)
            return;

        try
        {
            _IsLoadingDraft = true;
            StateHasChanged();

            // Query draft terbaru untuk user ini
            var listRes = await _InvestmentTransferService.List(new ListRequest
            {
                Start = 1,
                Length = 1,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("coreparticipantid", _LoggedUser.CoreParticipantId.ToString()),
                    new FilterRequest("status", StatusApproval.Draft.ToString())
                },
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            });

            if (listRes.Succeeded && listRes.List != null && listRes.List.Count > 0)
            {
                var draft = listRes.List.First();
                await LoadDraftData(draft.Id);
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat draft: {ex.Message}");
        }
        finally
        {
            _IsLoadingDraft = false;
            StateHasChanged();
        }
    }

    private async Task LoadDraftData(Guid investmentTransferId)
    {
        try
        {
            _IsLoadingDraft = true;
            StateHasChanged();

            // Load Investment Transfer
            var res = await _InvestmentTransferService.Get(investmentTransferId);
            if (!res.Succeeded || res.Data == null)
            {
                _Snackbar.ShowError("Gagal memuat data draft!");
                return;
            }

            var investmentTransfer = res.Data;
            _InvestmentTransferId = investmentTransfer.Id;
            _IsDraftMode = true;

            // Load Investment Transfer Items
            var itemsRes = await _InvestmentTransferItemService.List(new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("investmenttransferid", _InvestmentTransferId.ToString()),
                    new FilterRequest("isdeleted", "false")
                },
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            });

            var items = itemsRes.Succeeded && itemsRes.List != null ? itemsRes.List : new List<InvestmentTransferItemResponse>();
            
            // Component akan ready setelah render cycle selesai
            if (_InformasiPribadi != null)
            {
                // Langsung panggil LoadFromDraft jika component sudah ready
                await _InformasiPribadi.LoadFromDraft(investmentTransfer, items);
            }
            else
            {
                // Jika component belum ready, simpan data sementara
                // Akan dipanggil di OnAfterRenderAsync setelah component ready
                _PendingDraftData = investmentTransfer;
                _PendingDraftItems = items;
                StateHasChanged(); // Trigger render untuk memastikan component ready
            }

            _IsTab1Saved = true; // Data pribadi sudah tersimpan (karena draft)
            
            // Cek apakah semua dokumen mandatory sudah terupload langsung dari API
            var mandatoryModuls = new List<string>
            {
                "INV_TRF_FORMULIR_KLAIM",
                "INV_TRF_KARTU_PESERTA",
                "INV_TRF_SALINAN_KTP",
                "INV_TRF_SALINAN_KK",
                "INV_TRF_SALINAN_NOREK",
                "INV_TRF_SALINAN_NPWP",
                "INV_TRF_SK_PEMBERI_KERJA"
            };
            
            var docRes = await _RepositoryService.List(new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("code", _InvestmentTransferId.ToString()),
                    new FilterRequest("moduls", System.Text.Json.JsonSerializer.Serialize(mandatoryModuls))
                }
            });
            
            // Cek apakah semua mandatory sudah terupload
            bool allMandatoryUploaded = false;
            if (docRes.Succeeded && docRes.List != null)
            {
                var uploadedModuls = docRes.List.Select(x => x.Modul).Distinct().ToList();
                allMandatoryUploaded = mandatoryModuls.All(modul => uploadedModuls.Contains(modul));
            }
            
            _IsTab2Saved = allMandatoryUploaded;
            
            // Set active tab sesuai progress
            if (allMandatoryUploaded)
            {
                _ActiveTabIndex = 2; // Konfirmasi (karena semua dokumen sudah terupload)
            }
            else
            {
                _ActiveTabIndex = 1; // Upload Dokumen (karena masih ada dokumen yang belum terupload)
            }

            _Snackbar.ShowInfo("Draft berhasil dimuat. Anda dapat melanjutkan pengisian form.");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat draft: {ex.Message}");
        }
        finally
        {
            _IsLoadingDraft = false;
            StateHasChanged();
        }
    }

    private async Task Save()
    {
        if (_IsSaving)
            return;

        _IsSaving = true;
        StateHasChanged();

        try
        {
            if (_ActiveTabIndex == 0) // Informasi Pribadi
            {
                if (_InformasiPribadi != null)
                {
                    var result = await _InformasiPribadi.SaveData();
                    if (result.Succeeded && result.Data != Guid.Empty)
                    {
                        _InvestmentTransferId = result.Data;
                        _IsTab1Saved = true;
                        _ActiveTabIndex = 1; // Pindah ke Upload Dokumen
                        _Snackbar.ShowSuccess("Data Informasi Pribadi berhasil disimpan!");
                        StateHasChanged();
                    }
                }
            }
            else if (_ActiveTabIndex == 1) // Upload Dokumen
            {
                // Cek apakah semua dokumen mandatory sudah diupload
                if (_UploadDokumen != null)
                {
                    if (_UploadDokumen.IsAllMandatoryUploaded())
                    {
                        _IsTab2Saved = true;
                        _ActiveTabIndex = 2; // Pindah ke Konfirmasi
                        _Snackbar.ShowSuccess("Semua dokumen mandatory sudah terupload!");
                        StateHasChanged();
                    }
                    else
                    {
                        var missingDocs = _UploadDokumen.GetMissingMandatoryDocuments();
                        var missingDocsText = string.Join(", ", missingDocs);
                        _Snackbar.ShowError($"Mohon upload semua dokumen mandatory terlebih dahulu: {missingDocsText}");
                    }
                }
            }
            else if (_ActiveTabIndex == 2) // Konfirmasi
            {
                // Submit akan dilakukan di component Konfirmasi
                if (_Konfirmasi != null)
                {
                    var result = await _Konfirmasi.Submit();
                    if (result)
                    {
                        _Snackbar.ShowSuccess("Pengalihan Paket Investasi berhasil disubmit!");
                        Nav.NavigateTo("/InvestmentTransfer");
                    }
                }
            }
        }
        finally
        {
            _IsSaving = false;
            StateHasChanged();
        }
    }
    #endregion
}
