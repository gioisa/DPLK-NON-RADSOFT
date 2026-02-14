namespace Radsoft.DPLK.Front.App.Client.Pages.Registration.Component;

public partial class FormDataDiri : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            if (_Parent.ParticipantId != Guid.Empty)
                _ = GetData();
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
    private IProductService _ProductService { get; set; }
    [CascadingParameter]
    private Index _Parent { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;

    private MasterValue _GenderElement;
    private MasterValue _MaritalStatusElement;
    private MasterValue _IdTypeElement;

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
    private bool _ProductIsLoading;

    private ProductResponse _ProductSelectedItem = null;

    private ParticipantRequest _ParticipantRequest = new();
    private MasterValueReferenceModel _ProvinceOfBirthSelectedItem = null;
    private MasterValueReferenceModel _ReligionSelectedItem = null;
    private MasterValueReferenceModel _GenderSelectedItem = null;
    private MasterValueReferenceModel _MaritalStatusSelectedItem = null;
    private MasterValueReferenceModel _IdTypeSelectedItem = null;
    private MasterValueReferenceModel _OccupationStatusSelectedItem = null;
    private MasterValueReferenceModel _OccupationSelectedItem = null;

    private ParticipantAddressRequest _AddressIdentitasRequest = new();
    private MasterValueReferenceModel _AddressIdentitasProvinceSelectedItem = null;
    private MasterValueReferenceModel _AddressIdentitasCitySelectedItem = null;
    private MasterValueReferenceModel _AddressIdentitasDistrictSelectedItem = null;
    private MasterValueReferenceModel _AddressIdentitasVillageSelectedItem = null;

    private ParticipantAddressRequest _AddressKantorRequest = new();
    private MasterValueReferenceModel _AddressKantorProvinceSelectedItem = null;
    private MasterValueReferenceModel _AddressKantorCitySelectedItem = null;
    private MasterValueReferenceModel _AddressKantorDistrictSelectedItem = null;
    private MasterValueReferenceModel _AddressKantorVillageSelectedItem = null;

    private ParticipantAddressRequest _AddressKorespondensiRequest = new();
    private MasterValueReferenceModel _AddressKorespondensiProvinceSelectedItem = null;
    private MasterValueReferenceModel _AddressKorespondensiCitySelectedItem = null;
    private MasterValueReferenceModel _AddressKorespondensiDistrictSelectedItem = null;
    private MasterValueReferenceModel _AddressKorespondensiVillageSelectedItem = null;
    #endregion

    #region Method
    private IMask MaskNomor()
    {
        return new PatternMask("0000 0000 0000 0000 0000")
        {
            CleanDelimiters = true
        };
    }

    private IMask MaskNomor2()
    {
        return new PatternMask("#### #### #### #### ####")
        {
            MaskChars = [new MaskChar('#', @"[0-9a-zA-Z]")],
            CleanDelimiters = true
        };
    }

    private async Task<IEnumerable<ProductResponse>> SearchProduct(string value)
    {
        List<ProductResponse> result = [];
        try
        {
            var req = new ListRequest
            {
                Start = 1,
                Length = 11,
                Filter =
                [
                    new FilterRequest("status", StatusApproval.Approved.ToString()),
                    new FilterRequest("participanttype2", ProductParticipantType.Individu.ToString())
                ],
                Sort = new SortRequest("name", SortTypeEnum.ASC)
            };

            if (!string.IsNullOrEmpty(value))
                req.Filter.Add(new FilterRequest("search", value));

            var res = await _ProductService.List(req);

            if (res.Succeeded)
                result = res.List;
            else
                _Snackbar.ShowError($"Something went wrong while request at SearchProduct :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at SearchProduct :: {ex.Message}");
        }
        return result;
    }

    private async Task GetProduct(long id)
    {
        _ProductIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _ProductService.Get(id);
            if (res.Succeeded)
                _ProductSelectedItem = res.Data;
            else
                _Snackbar.ShowError($"Something went wrong while request at GetProduct :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetProduct :: {ex.Message}");
        }

        _ProductIsLoading = false;
        StateHasChanged();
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

    public async Task GetData()
    {
        _Parent.ShowLoading(true);

        try
        {
            var res = await _ParticipantService.InformasiPribadiGet(_Parent.ParticipantId);
            if (res.Succeeded)
            {
                _ = GetProduct(res.Data.Info.CoreProductId ?? 0);

                _ParticipantRequest = _Mapper.Map<ParticipantRequest>(res.Data.Info);

                _ProvinceOfBirthSelectedItem = res.Data.Info.PlaceOfBirthProvince;
                _ReligionSelectedItem = res.Data.Info.Religion;
                _OccupationStatusSelectedItem = res.Data.Info.OccupationStatus;
                _OccupationSelectedItem = res.Data.Info.Occupation;

                _ = _GenderElement.SetItem(res.Data.Info.Gender);
                _ = _MaritalStatusElement.SetItem(res.Data.Info.MaritalStatus);
                _ = _IdTypeElement.SetItem(res.Data.Info.IdCardType);

                _Parent.ParticipantAddressIdentitasId = res.Data.AddressIdentitas.Id;
                _AddressIdentitasRequest = _Mapper.Map<ParticipantAddressRequest>(res.Data.AddressIdentitas);
                _AddressIdentitasProvinceSelectedItem = res.Data.AddressIdentitas.Province;
                _AddressIdentitasCitySelectedItem = res.Data.AddressIdentitas.Municipal;
                _AddressIdentitasDistrictSelectedItem = res.Data.AddressIdentitas.District;
                _AddressIdentitasVillageSelectedItem = res.Data.AddressIdentitas.UrbanVillage;

                _Parent.ParticipantAddressKantorId = res.Data.AddressKantor.Id;
                _AddressKantorRequest = _Mapper.Map<ParticipantAddressRequest>(res.Data.AddressKantor);
                _AddressKantorProvinceSelectedItem = res.Data.AddressKantor.Province;
                _AddressKantorCitySelectedItem = res.Data.AddressKantor.Municipal;
                _AddressKantorDistrictSelectedItem = res.Data.AddressKantor.District;
                _AddressKantorVillageSelectedItem = res.Data.AddressKantor.UrbanVillage;

                _Parent.ParticipantAddressKorespondensiId = res.Data.AddressKorespondensi.Id;
                _AddressKorespondensiRequest = _Mapper.Map<ParticipantAddressRequest>(res.Data.AddressKorespondensi);
                _AddressKorespondensiProvinceSelectedItem = res.Data.AddressKorespondensi.Province;
                _AddressKorespondensiCitySelectedItem = res.Data.AddressKorespondensi.Municipal;
                _AddressKorespondensiDistrictSelectedItem = res.Data.AddressKorespondensi.District;
                _AddressKorespondensiVillageSelectedItem = res.Data.AddressKorespondensi.UrbanVillage;

                StateHasChanged();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData :: {ex.Message}");
        }

        _Parent.ShowLoading(false);
    }

    public async Task<StatusResponse> Save()
    {
        StatusResponse result = new();

        await _Form.Validate();

        if (!_FormIsValid)
        {
            _Snackbar.ShowWarning("Ada Beberapa Field Yang Belum Terisi!");
            return result;
        }

        if (!await _DialogService.Confirm())
            return result;

        _Parent.ShowLoading(true);

        try
        {
            _ParticipantRequest.CoreProductId = _ProductSelectedItem.CoreId;
            _ParticipantRequest.PlaceOfBirthProvinceCode = _ProvinceOfBirthSelectedItem.Code;
            _ParticipantRequest.ReligionCode = _ReligionSelectedItem.Code;
            _ParticipantRequest.GenderCode = _GenderSelectedItem.Code;
            _ParticipantRequest.MaritalStatusCode = _MaritalStatusSelectedItem.Code;
            _ParticipantRequest.IdCardTypeCode = _IdTypeSelectedItem.Code;
            _ParticipantRequest.OccupationStatusCode = _OccupationStatusSelectedItem.Code;
            _ParticipantRequest.OccupationCode = _OccupationSelectedItem.Code;

            _AddressIdentitasRequest.AddressTypeCode = "1";
            _AddressIdentitasRequest.ProvinceCode = _AddressIdentitasProvinceSelectedItem.Code;
            _AddressIdentitasRequest.MunicipalCode = _AddressIdentitasCitySelectedItem.Code;
            _AddressIdentitasRequest.DistrictCode = _AddressIdentitasDistrictSelectedItem.Code;
            _AddressIdentitasRequest.UrbanVillageCode = _AddressIdentitasVillageSelectedItem.Code;

            _AddressKantorRequest.AddressTypeCode = "2";
            _AddressKantorRequest.ProvinceCode = _AddressKantorProvinceSelectedItem.Code;
            _AddressKantorRequest.MunicipalCode = _AddressKantorCitySelectedItem.Code;
            _AddressKantorRequest.DistrictCode = _AddressKantorDistrictSelectedItem.Code;
            _AddressKantorRequest.UrbanVillageCode = _AddressKantorVillageSelectedItem.Code;

            _AddressKorespondensiRequest.AddressTypeCode = "3";
            _AddressKorespondensiRequest.ProvinceCode = _AddressKorespondensiProvinceSelectedItem.Code;
            _AddressKorespondensiRequest.MunicipalCode = _AddressKorespondensiCitySelectedItem.Code;
            _AddressKorespondensiRequest.DistrictCode = _AddressKorespondensiDistrictSelectedItem.Code;
            _AddressKorespondensiRequest.UrbanVillageCode = _AddressKorespondensiVillageSelectedItem.Code;

            ObjectResponse<ParticipantInformasiPribadiIdResponse> res = null;
            if (_Parent.ParticipantId == Guid.Empty)
                res = await _ParticipantService.InformasiPribadiAdd(new ParticipantInformasiPribadiRequest
                {
                    Identitas = _ParticipantRequest,
                    AddressIdentitas = _AddressIdentitasRequest,
                    AddressKantor = _AddressKantorRequest,
                    AddressKorespondensi = _AddressKorespondensiRequest
                });
            else
                res = await _ParticipantService.InformasiPribadiEdit(new EditParticipantInformasiPribadiRequest
                {
                    ParticipantId = _Parent.ParticipantId,
                    ParticipantAddressIdentitasId = _Parent.ParticipantAddressIdentitasId,
                    ParticipantAddressKantorId = _Parent.ParticipantAddressKantorId,
                    ParticipantAddressKorespondasiId = _Parent.ParticipantAddressKorespondensiId,
                    Identitas = _ParticipantRequest,
                    AddressIdentitas = _AddressIdentitasRequest,
                    AddressKantor = _AddressKantorRequest,
                    AddressKorespondensi = _AddressKorespondensiRequest
                });

            if (res != null && res.Succeeded)
            {
                _Snackbar.ShowSuccess("Proses Berhasil");
                _Parent.ParticipantId = res.Data.ParticipantId;
                _Parent.ParticipantAddressIdentitasId = res.Data.ParticipantAddressIdentitasId;
                _Parent.ParticipantAddressKantorId = res.Data.ParticipantAddressKantorId;
                _Parent.ParticipantAddressKorespondensiId = res.Data.ParticipantAddressKorespondensiId;

                result = res;
            }
            else if (res != null && !res.Succeeded)
                _Snackbar.ShowError($"Something went wrong while request at Save :: {res.GetErrorMessage()}");
            else if (res == null)
                _Snackbar.ShowError("Something Went Wrong! Response is Null!");

        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Save :: {ex.Message}");
        }

        _Parent.ShowLoading(false);

        return result;
    }
    #endregion
}
