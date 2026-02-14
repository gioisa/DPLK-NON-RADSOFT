using Microsoft.AspNetCore.Components.Forms;

namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Profile.Component;

public partial class Individu : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await GetParticipantChangeRequest();
            _ = GetData();
            _ = GetDataFile();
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
    private IMapper _Mapper { get; set; }
    [Inject]
    private IParticipantService _ParticipantService { get; set; }
    [Inject]
    private IRepositoryService _RepositoryService { get; set; }
    [Inject]
    private IParticipantChangeRequestService _ParticipantChangeRequestService { get; set; }
    [CascadingParameter]
    private Index _Parent { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    private MasterValue _AddressIdentitasProvinceElement;
    private MasterValue _AddressIdentitasCityElement;
    private MasterValue _AddressIdentitasDistrictElement;
    private MasterValue _AddressIdentitasVillageElement;

    private MasterValue _AddressKantorProvinceElement;
    private MasterValue _AddressKantorCityElement;
    private MasterValue _AddressKantorDistrictElement;
    private MasterValue _AddressKantorVillageElement;

    private MasterValue _AddressKorespondensiProvinceElement;
    private MasterValue _AddressKorespondensiCityElement;
    private MasterValue _AddressKorespondensiDistrictElement;
    private MasterValue _AddressKorespondensiVillageElement;
    #endregion

    #region Field
    private bool _FormIsValid;

    private bool _InformationIsLoading;
    private ParticipantResponse _Info = null;
    private ParticipantAddressResponse _AddressIdentitas = null;
    private ParticipantAddressResponse _AddressKantor = null;
    private ParticipantAddressResponse _AddressKorespondensi = null;

    private ParticipantRequest _InfoRequest = new();
    private ParticipantRequest _InfoRequestTemp = new();
    private MasterValueReferenceModel _InfoReligionSelectedItem = null;
    private MasterValueReferenceModel _InfoMaritalStatusSelectedItem = null;
    private MasterValueReferenceModel _InfoOccupationStatusSelectedItem = null;
    private MasterValueReferenceModel _InfoOccupationSelectedItem = null;

    private ParticipantAddressRequest _AddressIdentitasRequest = new();
    private ParticipantAddressRequest _AddressIdentitasRequestTemp = new();
    private MasterValueReferenceModel _AddressIdentitasProvinceSelectedItem = null;
    private MasterValueReferenceModel _AddressIdentitasCitySelectedItem = null;
    private MasterValueReferenceModel _AddressIdentitasDistrictSelectedItem = null;
    private MasterValueReferenceModel _AddressIdentitasVillageSelectedItem = null;

    private ParticipantAddressRequest _AddressKantorRequest = new();
    private ParticipantAddressRequest _AddressKantorRequestTemp = new();
    private MasterValueReferenceModel _AddressKantorProvinceSelectedItem = null;
    private MasterValueReferenceModel _AddressKantorCitySelectedItem = null;
    private MasterValueReferenceModel _AddressKantorDistrictSelectedItem = null;
    private MasterValueReferenceModel _AddressKantorVillageSelectedItem = null;

    private ParticipantAddressRequest _AddressKorespondensiRequest = new();
    private ParticipantAddressRequest _AddressKorespondensiRequestTemp = new();
    private MasterValueReferenceModel _AddressKorespondensiProvinceSelectedItem = null;
    private MasterValueReferenceModel _AddressKorespondensiCitySelectedItem = null;
    private MasterValueReferenceModel _AddressKorespondensiDistrictSelectedItem = null;
    private MasterValueReferenceModel _AddressKorespondensiVillageSelectedItem = null;

    private bool _FilesIsLoading;
    private List<FileViewModel> _Files =
    [
        new(1, ParticipantKelengkapanDokumen.Participant_Formulir_Pendaftaran.ToString(), "Formulir Pendaftaran", "Formulir pendaftaran sudah ditandatangani oleh peserta. Format dalam bentuk scan .pdf", true, [".pdf"], 2097152),
        new(2, ParticipantKelengkapanDokumen.Participant_Salinan_KTP.ToString(), "Kartu Identitas (KTP, PASPOR atau SIM)", "Format dalam bentuk .pdf atau .jpg", true, [".pdf", ".jpg", ".jpeg"], 2097152),
        new(3, ParticipantKelengkapanDokumen.Participant_Salinan_Kartu_Keluarga.ToString(), "Kartu Keluarga", "Format dalam bentuk scan .pdf", true, [".pdf"], 2097152),
        new(4, ParticipantKelengkapanDokumen.Participant_Buku_Tabungan.ToString(), "Buku Tabungan", "Scan buku tabungan, minimal 3 halaman histori transaksi terakhir. Format dalam bentuk scan .pdf", true, [".pdf"], 2097152),
        new(5, ParticipantKelengkapanDokumen.Participant_Salinan_NPWP.ToString(), "Kartu NPWP", "Format dalam bentuk .pdf atau .jpg", true, [".pdf", ".jpg", ".jpeg"], 2097152)
    ];

    private List<Guid> _FileDeleted = [];

    private ParticipantChangeRequestResponse _ChangeRequest = null;
    #endregion

    #region Method
    private void SetFormMode(bool value)
    {
        if (!value)
            SetDataRequest();

        _Parent.SetFormMode(value);
    }

    private async Task GetData()
    {
        _InformationIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _ParticipantService.InformasiPribadiGet(_Parent._MainContent._LoggedUser.ParticipantId);
            if (res.Succeeded)
            {
                _Info = res.Data.Info;
                _AddressIdentitas = res.Data.AddressIdentitas;
                _AddressKantor = res.Data.AddressKantor;
                _AddressKorespondensi = res.Data.AddressKorespondensi;

                SetDataRequest();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData :: {ex.Message}");
        }

        _InformationIsLoading = false;
        StateHasChanged();
    }

    private void SetDataRequest()
    {
        _InfoRequest = _Mapper.Map<ParticipantRequest>(_Info);
        _InfoRequestTemp = _Mapper.Map<ParticipantRequest>(_Info);

        _InfoReligionSelectedItem = _Info.Religion;
        _InfoMaritalStatusSelectedItem = _Info.MaritalStatus;
        _InfoOccupationStatusSelectedItem = _Info.OccupationStatus;
        _InfoOccupationSelectedItem = _Info.Occupation;

        _AddressIdentitasRequest = _Mapper.Map<ParticipantAddressRequest>(_AddressIdentitas);
        _AddressIdentitasRequestTemp = _Mapper.Map<ParticipantAddressRequest>(_AddressIdentitas);

        _AddressIdentitasProvinceSelectedItem = _AddressIdentitas.Province;
        _AddressIdentitasCitySelectedItem = _AddressIdentitas.Municipal;
        _AddressIdentitasDistrictSelectedItem = _AddressIdentitas.District;
        _AddressIdentitasVillageSelectedItem = _AddressIdentitas.UrbanVillage;

        _AddressKantorRequest = _Mapper.Map<ParticipantAddressRequest>(_AddressKantor);
        _AddressKantorRequestTemp = _Mapper.Map<ParticipantAddressRequest>(_AddressKantor);

        _AddressKantorProvinceSelectedItem = _AddressKantor.Province;
        _AddressKantorCitySelectedItem = _AddressKantor.Municipal;
        _AddressKantorDistrictSelectedItem = _AddressKantor.District;
        _AddressKantorVillageSelectedItem = _AddressKantor.UrbanVillage;

        _AddressKorespondensiRequest = _Mapper.Map<ParticipantAddressRequest>(_AddressKorespondensi);
        _AddressKorespondensiRequestTemp = _Mapper.Map<ParticipantAddressRequest>(_AddressKorespondensi);

        _AddressKorespondensiProvinceSelectedItem = _AddressKorespondensi.Province;
        _AddressKorespondensiCitySelectedItem = _AddressKorespondensi.Municipal;
        _AddressKorespondensiDistrictSelectedItem = _AddressKorespondensi.District;
        _AddressKorespondensiVillageSelectedItem = _AddressKorespondensi.UrbanVillage;

        _FileDeleted.Clear();

        foreach (var file in _Files)
        {
            var fileNew = file.Items.Where(a => a.Id == Guid.Empty).ToList();
            foreach (var del in fileNew)
            {
                file.Items.Remove(del);
            }
        }
    }

    private IMask MaskNomor()
    {
        return new PatternMask("0000 0000 0000 0000 0000")
        {
            CleanDelimiters = true
        };
    }

    private IMask MaskPhoneNumber()
    {
        return new PatternMask("0000 0000 0000")
        {
            CleanDelimiters = true
        };
    }

    private async Task RegionClear(int i, int type)
    {
        if (i <= 1)
        {
            switch (type)
            {
                case 1: await _AddressIdentitasCityElement.Clear(); break;
                case 2: await _AddressKantorCityElement.Clear(); break;
                case 3: await _AddressKorespondensiCityElement.Clear(); break;
            }
        }

        if (i <= 2)
        {
            switch (type)
            {
                case 1: await _AddressIdentitasDistrictElement.Clear(); break;
                case 2: await _AddressKantorDistrictElement.Clear(); break;
                case 3: await _AddressKorespondensiDistrictElement.Clear(); break;
            }
        }

        if (i <= 3)
        {
            switch (type)
            {
                case 1: await _AddressIdentitasVillageElement.Clear(); break;
                case 2: await _AddressKantorVillageElement.Clear(); break;
                case 3: await _AddressKorespondensiVillageElement.Clear(); break;
            }
        }
    }

    private string ValidatePhoneNumber(string value)
    {
        string result = null;
        try
        {
            if (!string.IsNullOrEmpty(value))
            {
                if (!value.StartsWith("0"))
                {
                    result = "Nomor tidak valid!";
                    return result;
                }

                if (value.Length > 13)
                {
                    result = "Panjang digit nomor tidak valid!";
                    return result;
                }
            }
        }
        catch
        {
            result = "Nomor tidak valid!";
        }
        return result;
    }

    private void AddressIdentitasCopyToAddressKorespondensi()
    {
        _AddressKorespondensiRequest.AddressLine1 = _AddressIdentitasRequest.AddressLine1;
        _AddressKorespondensiRequest.Rt = _AddressIdentitasRequest.Rt;
        _AddressKorespondensiRequest.Rw = _AddressIdentitasRequest.Rw;
        _AddressKorespondensiRequest.ZipCode = _AddressIdentitasRequest.ZipCode;
        _AddressKorespondensiRequest.Phone = _AddressIdentitasRequest.Phone;

        _AddressKorespondensiProvinceSelectedItem = _AddressIdentitasProvinceSelectedItem;
        _AddressKorespondensiCitySelectedItem = _AddressIdentitasCitySelectedItem;
        _AddressKorespondensiDistrictSelectedItem = _AddressIdentitasDistrictSelectedItem;
        _AddressKorespondensiVillageSelectedItem = _AddressIdentitasVillageSelectedItem;

        StateHasChanged();
    }

    private async Task GetDataFile()
    {
        _FilesIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _RepositoryService.List(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new("code", $"{_Parent._MainContent._LoggedUser.ParticipantId}"),
                    new("moduls", JsonSerializer.Serialize(Enum.GetNames<ParticipantKelengkapanDokumen>()))
                ],
                Sort = new("modul", SortTypeEnum.ASC)
            });

            if (res.Succeeded)
            {
                if (res.List.Count > 0)
                {
                    foreach (var item in _Files)
                    {
                        item.Items = [.. res.List
                            .Where(a => a.Modul == item.Kode)
                            .Select(a => new FileViewModel
                            {
                                Id = a.Id,
                                Kode = a.Modul,
                                Filename = a.FileName,
                                IsUploaded = true,
                                IsLoading = false
                            })];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataFile :: {ex.Message}");
        }

        _FilesIsLoading = false;
        StateHasChanged();
    }

    private async Task UploadFileChanged(InputFileChangeEventArgs e, FileViewModel m)
    {
        try
        {
            var fileOverSizeLimit = e.GetMultipleFiles(e.FileCount)
                .Where(d => d.Size > m.Size)
                .ToList();
            if (fileOverSizeLimit.Count > 0)
            {
                string html = "<p>Berikut Adalah File Yang Ukurannya Tidak Boleh Lebih Besar Dari 2MB.</p> <ul style='list-style: initial !important;'>";
                html += string.Join("", fileOverSizeLimit.Select(_ => $"<li>{_.Name}</li>").ToList());
                html += "</ul>";
                _ = _DialogService.ShowError(message: html);
                return;
            }

            var files = e.GetMultipleFiles(e.FileCount);
            var exts = files.Select(a => StaticMethod.GetExtension(a.Name.ToLower())).ToList();

            if (exts.Any(a => !m.AcceptTypes.Contains(a)))
            {
                _ = _DialogService.ShowError(message: $"<p>Format file yang harus diupload adalah {m.GetAcceptType()}</p>");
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
                    Id = Guid.Empty,
                    Kode = m.Kode,
                    Filename = file.Name,
                    MimeType = file.ContentType,
                    FileBytes = buffers
                });
            }

            StateHasChanged();
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at UploadFilePerubahan :: {ex.Message}");
        }
    }

    private async Task PreviewFile(FileViewModel m)
    {
        m.IsLoading = true;
        StateHasChanged();

        try
        {
            if (m.IsUploaded)
            {
                var res = await _RepositoryService.GetByte(m.Id);
                if (res.Succeeded)
                    ShowDialogPreviewFile(res.Data.MimeType, res.Data.File, res.Data.Filename);
                else
                    _Snackbar.ShowError($"Something went wrong while request at Preview File :: {res.GetErrorMessage()}");
            }
            else
                ShowDialogPreviewFile(m.MimeType, m.FileBytes, m.Filename);
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Preview File :: {ex.Message}");
        }

        m.IsLoading = false;
        StateHasChanged();
    }

    private void ShowDialogPreviewFile(string mimeType, byte[] bytes, string filename)
    {
        _ = _DialogService.ShowAsync<DialogPreviewFile>($"Preview '{filename}'", new DialogParameters
        {
            ["MimeType"] = mimeType,
            ["FileBytes"] = bytes
        }, DialogWidth.FullScreen);
    }

    private void DeleteFile(string kode, FileViewModel m)
    {
        if (m.Id == Guid.Empty)
        {
            var file = _Files
                .Where(a => a.Kode == kode)
                .Select(a => a.Items)
                .FirstOrDefault();
            file.Remove(m);
        }
        else
            _FileDeleted.Add(m.Id);
    }

    private string TextClasses(FileViewModel m)
    {
        string result = string.Empty;
        if (_FileDeleted.Contains(m.Id))
            result = "text-danger fw-bold";
        else if (m.Id == Guid.Empty)
            result = "text-success fw-bold";
        return result;
    }

    private Color IconColor(FileViewModel m)
    {
        Color result = Color.Default;
        if (_FileDeleted.Contains(m.Id))
            result = Color.Error;
        else if (m.Id == Guid.Empty)
            result = Color.Success;
        return result;
    }

    private async Task GetParticipantChangeRequest()
    {
        try
        {
            var res = await _ParticipantChangeRequestService.List(new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                [
                    new("status", StatusApproval.ProcessApprovalEdit.ToString()),
                    new("participanttype", _Parent._MainContent._LoggedUser.ParticipantType.ToString()),
                    new("participantid", _Parent._MainContent._LoggedUser.ParticipantId.ToString())
                ],
                Sort = new("createdat", SortTypeEnum.DESC)
            });

            if (res.Succeeded)
            {
                _ChangeRequest = res.List.FirstOrDefault();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Participant Change Request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Participant Change Request :: {ex.Message}");
        }
    }

    private async Task Submit()
    {
        var fieldEdited = await GetFieldEdited();
        //Console.WriteLine(JsonSerializer.Serialize(fieldEdited.Data));
        if (!fieldEdited.Status)
            return;

        foreach (var _ in fieldEdited.Data.ToList())
        {
            if (_.Items.Count == 0)
                fieldEdited.Data.Remove(_);
        }

        if (fieldEdited.Data.Count == 0)
        {
            _Snackbar.ShowInfo("Tidak Ada Perubahan Data");
            return;
        }

        if (!await _DialogService.Confirm())
            return;

        _Parent._MainContent.ShowLoading(true);
        StateHasChanged();

        try
        {
            var res = await _ParticipantChangeRequestService.Submit(new SubmitParticipantChangeRequestRequest
            {
                CoreParticipantId = _Parent._MainContent._LoggedUser.CoreParticipantId,
                ParticipantId = _Parent._MainContent._LoggedUser.ParticipantId,
                ParticipantType = _Parent._MainContent._LoggedUser.ParticipantType,
                DataChange = JsonSerializer.Serialize(fieldEdited.Data)
            });

            if (res.Succeeded)
            {
                SetFormMode(false);
                _Snackbar.ShowSuccess("Process Successful");
                await GetParticipantChangeRequest();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Submit :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

        _Parent._MainContent.ShowLoading(false);
        StateHasChanged();
    }

    private async Task<(bool Status, List<CompareDataWrapper> Data)> GetFieldEdited()
    {
        List<CompareDataWrapper> result = [];
        try
        {
            #region Validasi
            await _Form.Validate();
            
            List<string> resultValidasi = [];

            if (!_FormIsValid)
                resultValidasi.Add("Ada beberapa field yang belum terisi!");

            foreach (var file in _Files)
            {
                if (file.Items.Count == 0)
                    resultValidasi.Add($"Belum ada lampiran file untuk <span class='fw-semibold'>{file.Title}</span>");
                else if (!file.Items.Any(a => a.Id == Guid.Empty) && file.Items.Any(a => a.Id != Guid.Empty && _FileDeleted.Contains(a.Id)))
                    resultValidasi.Add($"Ada lampiran file yang akan dihapus di \"{file.Title}\", Harap lampirkan file yang baru");
            }


            if (resultValidasi.Count > 0)
            {
                _ = _DialogService.ShowError(message: $"<ul style='list-style: initial !important;'>{(string.Join("", resultValidasi.Select(a => $"<li>{a}</li>")))}</ul>");
                return (false, result);
            }
            #endregion

            #region Info
            _InfoRequest.ReligionCode = _InfoReligionSelectedItem.Code ?? _InfoRequest.ReligionCode;
            _InfoRequest.MaritalStatusCode = _InfoMaritalStatusSelectedItem.Code ?? _InfoRequest.MaritalStatusCode;
            _InfoRequest.OccupationStatusCode = _InfoOccupationStatusSelectedItem.Code ?? _InfoRequest.OccupationStatusCode;
            _InfoRequest.OccupationCode = _InfoOccupationSelectedItem.Code ?? _InfoRequest.OccupationCode;
            _InfoRequest.OccupationStatusOther = _InfoRequest.OccupationStatusCode == "999" ? _InfoRequest?.OccupationStatusOther ?? string.Empty : string.Empty;
            _InfoRequest.OccupationOther = _InfoRequest.OccupationCode == "999" ? _InfoRequest?.OccupationOther ?? string.Empty : string.Empty;

            var info = new CompareDataWrapper(_Info.CoreParticipantId.ToString(), "Informasi", CompareMethod.DoCompareData(_InfoRequestTemp, _InfoRequest));
            var infoReligionCode = info.Items.Where(_ => _.Field == "ReligionCode").FirstOrDefault();
            if (infoReligionCode != null)
            {
                infoReligionCode.BeforeValueText = _Info?.Religion?.Value ?? string.Empty;
                infoReligionCode.AfterValueText = _InfoReligionSelectedItem.Value;
            }

            var infoMaritalStatusCode = info.Items.Where(_ => _.Field == "MaritalStatusCode").FirstOrDefault();
            if (infoMaritalStatusCode != null)
            {
                infoMaritalStatusCode.BeforeValueText = _Info?.MaritalStatus?.Value ?? string.Empty;
                infoMaritalStatusCode.AfterValueText = _InfoMaritalStatusSelectedItem.Value;
            }

            var infoOccupationStatusCode = info.Items.Where(_ => _.Field == "OccupationStatusCode").FirstOrDefault();
            if (infoOccupationStatusCode != null)
            {
                infoOccupationStatusCode.BeforeValueText = _Info?.OccupationStatus?.Value ?? string.Empty;
                infoOccupationStatusCode.AfterValueText = _InfoOccupationStatusSelectedItem.Value;
            }

            var infoOccupationCode = info.Items.Where(_ => _.Field == "OccupationCode").FirstOrDefault();
            if (infoOccupationCode != null)
            {
                infoOccupationCode.BeforeValueText = _Info?.Occupation?.Value ?? string.Empty;
                infoOccupationCode.AfterValueText = _InfoOccupationSelectedItem.Value;
            }

            result.Add(info);
            #endregion

            #region Address Identitas
            _AddressIdentitasRequest.ProvinceCode = _AddressIdentitasProvinceSelectedItem?.Code ?? _AddressIdentitasRequest.ProvinceCode;
            _AddressIdentitasRequest.MunicipalCode = _AddressIdentitasCitySelectedItem?.Code ?? _AddressIdentitasRequest.MunicipalCode;
            _AddressIdentitasRequest.DistrictCode = _AddressIdentitasDistrictSelectedItem?.Code ?? _AddressIdentitasRequest.DistrictCode;
            _AddressIdentitasRequest.UrbanVillageCode = _AddressIdentitasVillageSelectedItem?.Code ?? _AddressIdentitasRequest.UrbanVillageCode;

            var addressIdentitas = new CompareDataWrapper(_AddressIdentitas.CoreParticipantAddressId.ToString(), "AddressIdentitas", CompareMethod.DoCompareData(_AddressIdentitasRequestTemp, _AddressIdentitasRequest));

            var addressIdentitasProvinceCode = addressIdentitas.Items.Where(_ => _.Field == "ProvinceCode").FirstOrDefault();
            if (addressIdentitasProvinceCode != null)
            {
                addressIdentitasProvinceCode.BeforeValueText = _AddressIdentitas?.Province?.Value ?? string.Empty;
                addressIdentitasProvinceCode.AfterValueText = _AddressIdentitasProvinceSelectedItem?.Value ?? string.Empty;
            }

            var addressIdentitasMunicipalCode = addressIdentitas.Items.Where(_ => _.Field == "MunicipalCode").FirstOrDefault();
            if (addressIdentitasMunicipalCode != null)
            {
                addressIdentitasMunicipalCode.BeforeValueText = _AddressIdentitas?.Municipal?.Value ?? string.Empty;
                addressIdentitasMunicipalCode.AfterValueText = _AddressIdentitasCitySelectedItem?.Value ?? string.Empty;
            }

            var addressIdentitasDistrictCode = addressIdentitas.Items.Where(_ => _.Field == "DistrictCode").FirstOrDefault();
            if (addressIdentitasDistrictCode != null)
            {
                addressIdentitasDistrictCode.BeforeValueText = _AddressIdentitas?.District?.Value ?? string.Empty;
                addressIdentitasDistrictCode.AfterValueText = _AddressIdentitasDistrictSelectedItem?.Value ?? string.Empty;
            }

            var addressIdentitasUrbanVillageCode = addressIdentitas.Items.Where(_ => _.Field == "UrbanVillageCode").FirstOrDefault();
            if (addressIdentitasUrbanVillageCode != null)
            {
                addressIdentitasUrbanVillageCode.BeforeValueText = _AddressIdentitas?.UrbanVillage?.Value ?? string.Empty;
                addressIdentitasUrbanVillageCode.AfterValueText = _AddressIdentitasVillageSelectedItem?.Value ?? string.Empty;
            }

            result.Add(addressIdentitas);
            #endregion

            #region Address Kantor
            _AddressKantorRequest.ProvinceCode = _AddressKantorProvinceSelectedItem?.Code ?? _AddressKantorRequest.ProvinceCode;
            _AddressKantorRequest.MunicipalCode = _AddressKantorCitySelectedItem?.Code ?? _AddressKantorRequest.MunicipalCode;
            _AddressKantorRequest.DistrictCode = _AddressKantorDistrictSelectedItem?.Code ?? _AddressKantorRequest.DistrictCode;
            _AddressKantorRequest.UrbanVillageCode = _AddressKantorVillageSelectedItem?.Code ?? _AddressKantorRequest.UrbanVillageCode;

            var addressKantor = new CompareDataWrapper(_AddressKantor.CoreParticipantAddressId.ToString(), "AddressKantor", CompareMethod.DoCompareData(_AddressKantorRequestTemp, _AddressKantorRequest));

            var addressKantorProvinceCode = addressKantor.Items.Where(_ => _.Field == "ProvinceCode").FirstOrDefault();
            if (addressKantorProvinceCode != null)
            {
                addressKantorProvinceCode.BeforeValueText = _AddressKantor?.Province?.Value ?? string.Empty;
                addressKantorProvinceCode.AfterValueText = _AddressKantorProvinceSelectedItem?.Value ?? string.Empty;
            }

            var addressKantorMunicipalCode = addressKantor.Items.Where(_ => _.Field == "MunicipalCode").FirstOrDefault();
            if (addressKantorMunicipalCode != null)
            {
                addressKantorMunicipalCode.BeforeValueText = _AddressKantor?.Municipal?.Value ?? string.Empty;
                addressKantorMunicipalCode.AfterValueText = _AddressKantorCitySelectedItem?.Value ?? string.Empty;
            }

            var addressKantorDistrictCode = addressKantor.Items.Where(_ => _.Field == "DistrictCode").FirstOrDefault();
            if (addressKantorDistrictCode != null)
            {
                addressKantorDistrictCode.BeforeValueText = _AddressKantor?.District?.Value ?? string.Empty;
                addressKantorDistrictCode.AfterValueText = _AddressKantorDistrictSelectedItem?.Value ?? string.Empty;
            }

            var addressKantorUrbanVillageCode = addressKantor.Items.Where(_ => _.Field == "UrbanVillageCode").FirstOrDefault();
            if (addressKantorUrbanVillageCode != null)
            {
                addressKantorUrbanVillageCode.BeforeValueText = _AddressKantor?.UrbanVillage?.Value ?? string.Empty;
                addressKantorUrbanVillageCode.AfterValueText = _AddressKantorVillageSelectedItem?.Value ?? string.Empty;
            }

            result.Add(addressKantor);
            #endregion

            #region Address Korespondensi
            _AddressKorespondensiRequest.ProvinceCode = _AddressKorespondensiProvinceSelectedItem?.Code ?? _AddressKorespondensiRequest.ProvinceCode;
            _AddressKorespondensiRequest.MunicipalCode = _AddressKorespondensiCitySelectedItem?.Code ?? _AddressKorespondensiRequest.MunicipalCode;
            _AddressKorespondensiRequest.DistrictCode = _AddressKorespondensiDistrictSelectedItem?.Code ?? _AddressKorespondensiRequest.DistrictCode;
            _AddressKorespondensiRequest.UrbanVillageCode = _AddressKorespondensiVillageSelectedItem?.Code ?? _AddressKorespondensiRequest.UrbanVillageCode;

            var addressKorespondensi = new CompareDataWrapper(_AddressKorespondensi.CoreParticipantAddressId.ToString(), "AddressKorespondensi", CompareMethod.DoCompareData(_AddressKorespondensiRequestTemp, _AddressKorespondensiRequest));

            var addressKorespondensiProvinceCode = addressKorespondensi.Items.Where(_ => _.Field == "ProvinceCode").FirstOrDefault();
            if (addressKorespondensiProvinceCode != null)
            {
                addressKorespondensiProvinceCode.BeforeValueText = _AddressKorespondensi?.Province?.Value ?? string.Empty;
                addressKorespondensiProvinceCode.AfterValueText = _AddressKorespondensiProvinceSelectedItem?.Value ?? string.Empty;
            }

            var addressKorespondensiMunicipalCode = addressKorespondensi.Items.Where(_ => _.Field == "MunicipalCode").FirstOrDefault();
            if (addressKorespondensiMunicipalCode != null)
            {
                addressKorespondensiMunicipalCode.BeforeValueText = _AddressKorespondensi?.Municipal?.Value ?? string.Empty;
                addressKorespondensiMunicipalCode.AfterValueText = _AddressKorespondensiCitySelectedItem?.Value ?? string.Empty;
            }

            var addressKorespondensiDistrictCode = addressKorespondensi.Items.Where(_ => _.Field == "DistrictCode").FirstOrDefault();
            if (addressKorespondensiDistrictCode != null)
            {
                addressKorespondensiDistrictCode.BeforeValueText = _AddressKorespondensi?.District?.Value ?? string.Empty;
                addressKorespondensiDistrictCode.AfterValueText = _AddressKorespondensiDistrictSelectedItem?.Value ?? string.Empty;
            }

            var addressKorespondensiUrbanVillageCode = addressKorespondensi.Items.Where(_ => _.Field == "UrbanVillageCode").FirstOrDefault();
            if (addressKorespondensiUrbanVillageCode != null)
            {
                addressKorespondensiUrbanVillageCode.BeforeValueText = _AddressKorespondensi?.UrbanVillage?.Value ?? string.Empty;
                addressKorespondensiUrbanVillageCode.AfterValueText = _AddressKorespondensiVillageSelectedItem?.Value ?? string.Empty;
            }

            result.Add(addressKorespondensi);
            #endregion

            #region File
            var obj = new CompareDataWrapper
            {
                Id = "0",
                Section = "File",
                Items = []
            };

            foreach (var item in _Files)
            {
                foreach (var _item in item.Items)
                {
                    var objItem = new CompareData
                    {
                        Field = _item.Kode
                    };

                    if (_item.Id == Guid.Empty)
                    {
                        objItem.Type = "Add";
                        objItem.AfterValue = JsonSerializer.Serialize(new FileModel(_item.Filename, _item.MimeType, _item.Base64));
                        objItem.AfterValueText = _item.Filename;
                        obj.Items.Add(objItem);
                    }
                    else if (_item.Id != Guid.Empty && _FileDeleted.Contains(_item.Id))
                    {
                        objItem.Type = "Delete";
                        objItem.BeforeValueText = _item.Filename;
                        objItem.AfterValue = _item.Id.ToString();
                        objItem.AfterValueText = "File Akan Dihapus";
                        obj.Items.Add(objItem);
                    }
                }
            }

            result.Add(obj);
            #endregion
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetFieldEdited :: {ex.Message}");
        }
        return (true, result);
    }
    #endregion
}
