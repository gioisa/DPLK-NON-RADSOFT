using System.ComponentModel.DataAnnotations;

namespace Radsoft.DPLK.Front.App.Client.Pages.InvestmentTransfer.Component;

public partial class InformasiPribadi : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _IsLoading = true;
            StateHasChanged();
            
            _LoggedUser = await _TokenService.GetUserInfo();
            
            if (InvestmentTransferId == Guid.Empty)
            {
                // Load data sesuai urutan UI
                await LoadProductData();
                SetDefaultFormDate();
                
                // Load data participant berdasarkan mode
                // Individu Mode: load data participant individu
                // Member Mode: load data group participant member
                // Perusahaan Mode: belum diimplementasikan (untuk PIC yang membuat Investment Transfer untuk semua member)
                if (_IsIndividuMode)
                {
                    await LoadParticipantData(_LoggedUser.ParticipantId);
                }
                else if (_IsMemberMode)
                {
                    await LoadMemberData(_LoggedUser.GroupParticipantMemberId);
                }
                // TODO: Implementasi untuk _IsCompanyMode jika diperlukan
                await LoadParticipantDataDetails();
            }
            else if (!_IsDataLoaded)
            {
                // Jika ada InvestmentTransferId tapi belum ter-load, coba load draft
                // Ini untuk kasus jika LoadFromDraft() belum dipanggil dari parent
                await LoadDraftIfNeeded();
            }
            
            _IsLoading = false;
            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Parameter]
    public Guid InvestmentTransferId { get; set; } = Guid.Empty;
    
    [Inject]
    private IProductService _ProductService { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IParticipantService _ParticipantService { get; set; }
    [Inject]
    private IGroupParticipantService _GroupParticipantService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IFundPositionService _FundPositionService { get; set; }
    [Inject]
    private IInvestmentTransferService _InvestmentTransferService { get; set; }
    [Inject]
    private IInvestmentTransferItemService _InvestmentTransferItemService { get; set; }
    #endregion

    #region Element

    #endregion

    #region Field
    // Produk, Tanggal Formulir, Tanggal Pembayaran
    private ProductResponse _SelectedProduct = null;
    private DateTime? _FormDate = DateTime.Today;
    private DateTime? _PaymentDate = DateTime.Today;

    // Pihak Yang Berwenang Atau Paket Investasi
    private PihakYangBerwenangDataForm _PihakYangBerwenangData = new();

    // Data Pribadi
    private ParticipantDataForm _ParticipantData = new();
    private ParticipantMiniInfoResponse _ParticipantInfo = new();
    
    // Alamat Lengkap
    private AddressDataForm _AddressData = new();

    // Basis Pengalihan Paket Investasi
    private TransferBasisForm _TransferBasis = new();

    // Pengalihan Paket Investasi
    private TransferForm _TransferForm = new();
    private List<TransferDataRow> _TransferList = new();
    private int _CurrentPage = 1;
    private FundPositionResponse _FundOutReference = null;
    private FundResponse _FundInReference = null;

    // Logged User
    // Mode: 
    // - Individu Mode: ParticipantType.Individu
    // - Perusahaan Mode (Group): ParticipantType.Group && IsPic
    // - Member Mode: ParticipantType.Group && !IsPic
    private LoggedUserInfoModel _LoggedUser = null;
    private bool _IsIndividuMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Individu;
    private bool _IsCompanyMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic;
    private bool _IsMemberMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic;
    private bool _IsDataLoaded = false;
    private bool _IsLoading = true; // Set true by default untuk menampilkan loading saat awal masuk halaman

    //Excluded Fund Position Reference
    private long _FundFromId = 0;
    #endregion

    #region Method

    #region Produk, Tanggal Formulir, Tanggal Pembayaran
    private async Task LoadProductData()
    {
        try
        {
            if (_LoggedUser?.CoreProductId > 0)
            {
                var res = await _ProductService.Get(_LoggedUser.CoreProductId);
                if (res.Succeeded && res.Data != null)
                {
                    _SelectedProduct = res.Data;
                }
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data produk: {ex.Message}");
        }
    }

    private void SetDefaultFormDate()
    {
        _FormDate = DateTime.Today;
    }

    private async Task<IEnumerable<ProductResponse>> SearchProduct(string value, CancellationToken cancellationToken)
    {
        List<ProductResponse> result = [];
        try
        {
            var listRequest = new ListRequest
            {
                Start = 1,
                Length = 10,
                Sort = new SortRequest("name", SortTypeEnum.ASC)
            };

            if (!string.IsNullOrWhiteSpace(value))
            {
                listRequest.Filter = new List<FilterRequest>
                {
                    new FilterRequest("name", value)
                };
            }

            var res = await _ProductService.List(listRequest);
            if (res.Succeeded && res.List != null)
            {
                result = res.List;
            }
        }
        catch (Exception)
        {
        }

        return result;
    }
    #endregion

    #region Participant
    private async Task LoadParticipantDataDetails()
    {
        if (_LoggedUser == null)
            return;

        try
        {
            // Individu Mode: load data participant individu
            if (_IsIndividuMode)
            {
                var res = await _ParticipantService.GetMiniInfo(_LoggedUser.CoreParticipantId);

                if (res.Succeeded && res.Data != null)
                {
                    _ParticipantInfo = res.Data;
                }
                else
                {
                    _Snackbar.ShowError($"Gagal mengambil data participant: {res.GetErrorMessage()}");
                }
            }
            // Perusahaan Mode (Group PIC): load data group participant
            else if (_IsCompanyMode)
            {
                if (_LoggedUser.CoreParticipantId > 0)
                {
                    var participantRes = await _ParticipantService.GetMiniInfo(_LoggedUser.CoreParticipantId);
                    if (participantRes.Succeeded && participantRes.Data != null)
                    {
                        _ParticipantInfo = participantRes.Data;
                    }
                }

                var groupRes = await _GroupParticipantService.GetMiniInfo(_LoggedUser.CoreGroupParticipantId);

                if (groupRes.Succeeded && groupRes.Data != null)
                {
                    if (_ParticipantInfo == null)
                    {
                        _ParticipantInfo = new ParticipantMiniInfoResponse();
                    }
                    _ParticipantInfo.Name = groupRes.Data.Name;
                    _ParticipantInfo.RiskProfileName = groupRes.Data.RiskProfileName;
                }
                else
                {
                    _Snackbar.ShowError($"Gagal mengambil data group participant: {groupRes.GetErrorMessage()}");
                }
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error: {ex.Message}");
        }

        StateHasChanged();
    }
    #endregion

    #region Data Pribadi
    private async Task LoadParticipantData(Guid participantId)
    {
        try
        {
            var res = await _ParticipantService.InformasiPribadiGet(participantId);
            if (res.Succeeded && res.Data != null)
            {
                var data = res.Data;

                // Data Pribadi
                _ParticipantData.Name = data.Info.Name ?? string.Empty;
                _ParticipantData.NameAlias = data.Info.NameAlias ?? string.Empty;
                _ParticipantData.DateOfBirth = data.Info.DateOfBirth;
                _ParticipantData.PlaceOfBirth = data.Info.PlaceOfBirth ?? string.Empty;
                _ParticipantData.ProvinceOfBirth = data.Info.PlaceOfBirthProvince;
                _ParticipantData.Gender = data.Info.Gender;
                _ParticipantData.IdentityNumber = data.Info.IdCardNumber ?? string.Empty;
                _ParticipantData.Religion = data.Info.Religion;
                _ParticipantData.MothersMaidenName = data.Info.MothersMaidenName ?? string.Empty;
                _ParticipantData.Email = data.Info.Email ?? string.Empty;

                // Alamat Lengkap
                if (data.AddressIdentitas != null)
                {
                    _AddressData.Address = data.AddressIdentitas.AddressLine1 ?? string.Empty;
                    _AddressData.Rt = data.AddressIdentitas.Rt ?? string.Empty;
                    _AddressData.Rw = data.AddressIdentitas.Rw ?? string.Empty;
                    _AddressData.ZipCode = data.AddressIdentitas.ZipCode ?? string.Empty;
                    _AddressData.AddressType = data.AddressIdentitas.AddressType;
                    _AddressData.Province = data.AddressIdentitas.Province;
                    _AddressData.City = data.AddressIdentitas.Municipal;
                    _AddressData.District = data.AddressIdentitas.District;
                    _AddressData.SubDistrict = data.AddressIdentitas.UrbanVillage;
                }

                _AddressData.Handphone = data.Info.MobilePhone ?? string.Empty;

                _IsDataLoaded = true;
            }
            else
            {
                _Snackbar.ShowError($"Gagal memuat data peserta: {res.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data peserta: {ex.Message}");
        }
    }

    private async Task LoadMemberData(Guid groupParticipantMemberId)
    {
        try
        {
            var res = await _GroupParticipantService.MemberDetail(groupParticipantMemberId);
            if (res.Succeeded && res.Data != null)
            {
                var data = res.Data;

                // Data Pribadi
                _ParticipantData.Name = data.Name ?? string.Empty;
                _ParticipantData.DateOfBirth = data.DateOfBirth;
                _ParticipantData.PlaceOfBirth = data.PlaceOfBirth ?? string.Empty;
                _ParticipantData.ProvinceOfBirth = data.Province;
                _ParticipantData.Gender = data.Gender;
                _ParticipantData.IdentityNumber = data.IdCardNumber ?? string.Empty;
                _ParticipantData.Email = data.Email ?? string.Empty;

                // Alamat Lengkap
                LoadMemberAddress(data);

                _IsDataLoaded = true;
            }
            else
            {
                _Snackbar.ShowError($"Gagal memuat data member: {res.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data member: {ex.Message}");
        }
    }
    #endregion

    #region Alamat Lengkap
    private void RegionClear(int level)
    {
        if (level <= 1)
        {
            _AddressData.City = null;
        }

        if (level <= 2)
        {
            _AddressData.District = null;
        }

        if (level <= 3)
        {
            _AddressData.SubDistrict = null;
        }

        StateHasChanged();
    }

    private void LoadMemberAddress(dynamic data)
    {
        _AddressData.Address = data.AddressLine1 ?? string.Empty;
        _AddressData.Rt = data.Rt ?? string.Empty;
        _AddressData.Rw = data.Rw ?? string.Empty;
        _AddressData.ZipCode = data.ZipCode ?? string.Empty;
        _AddressData.Province = data.Province;
        _AddressData.City = data.Municipal;
        _AddressData.District = data.District;
        _AddressData.SubDistrict = data.UrbanVillage;
        _AddressData.Handphone = data.MobilePhone ?? string.Empty;
    }
    #endregion

    #region Basis Pengalihan Paket Investasi
    private string GetBasisFormTitle()
    {
        if (_TransferBasis.TransferBasisSelected == TransferValueBaseType.None)
        {
            return "-";
        }

        return _TransferBasis.TransferBasisSelected switch
        {
            TransferValueBaseType.Unit => "Unit",
            TransferValueBaseType.Nominal => "Nominal",
            TransferValueBaseType.AllUnit => "Seluruh Unit",
            _ => "-"
        };
    }

    private void OnTransferBasisChanged(TransferValueBaseType value)
    {
        _TransferBasis.TransferBasisSelected = value;
        
        // Reset semua form di card Pengalihan Paket Investasi
        _FundOutReference = null;
        _FundInReference = null;
        _TransferForm.BasisValue = null;
        _TransferForm.MaxBasisValue = null;
        _FundFromId = 0;
        
        StateHasChanged();
    }

    #endregion

    #region Pengalihan Paket Investasi
    private async Task ShowDialogReferenceFundOut()
    {
        if (_LoggedUser == null)
        {
            _Snackbar.ShowError("Data user tidak ditemukan!");
            return;
        }

        if (_SelectedProduct == null)
        {
            _Snackbar.ShowError("Silakan pilih Produk terlebih dahulu!");
            return;
        }

        var param = new DialogParameters
        {
            { "CoreParticipantId", _LoggedUser.CoreParticipantId },
            { "ParticipantTypeParam", _LoggedUser.ParticipantType },
            { "CoreProductId", _SelectedProduct?.CoreId }
        };

        var dialog = await _DialogService.ShowAsync<DialogFundPositionReference>("Fund Position Referensi", param, DialogWidth.XL);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            var dataFundPosition = dialogResult.Data as FundPositionResponse;
            if (dataFundPosition != null)
            {
                _FundOutReference = dataFundPosition;
                _FundFromId = _FundOutReference.CoreFundId ?? 0;
                if (_TransferBasis.TransferBasisSelected == TransferValueBaseType.AllUnit)
                {
                    _TransferForm.MaxBasisValue = _FundOutReference.Unit;
                }
                if (_TransferBasis.TransferBasisSelected == TransferValueBaseType.Nominal)
                {
                    _TransferForm.MaxBasisValue = (_FundOutReference.MarketValue + _FundOutReference.EmployerMarketValue);
                }
                else
                {
                    _TransferForm.MaxBasisValue = _FundOutReference.Unit;
                }
                    StateHasChanged();
            }
        }
    }

    private void OnClearReferenceFundOut()
    {
        _FundOutReference = null;
        _FundFromId = 0;
        StateHasChanged();
    }

    private async Task ShowDialogReferenceFundIn()
    {
        List<string> ids =
        [
            _FundFromId.ToString()
        ];
        List<FilterRequest> filters =
        [
            new FilterRequest("additional_filter", "exclude_fund_ids"),
            new FilterRequest("additional_filter_fund_ids", JsonSerializer.Serialize(ids))
        ];
        var param = new DialogParameters
        {
            { "Filters", filters }
        };
        var dialog = await _DialogService.ShowAsync<DialogFundReference>("Fund Referensi", param, DialogWidth.LG);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            var dataFund = dialogResult.Data as FundResponse;
            if (!_IsMemberMode)
                _FundInReference = dataFund;

            StateHasChanged();
        }
    }

    private void OnClearReferenceFundIn()
    {
        _FundInReference = null;
        StateHasChanged();
    }

    private void AddTransferData()
    {
        // Validasi form
        if (_FundOutReference == null)
        {
            _Snackbar.ShowError("Silakan pilih Fund Keluar terlebih dahulu!");
            return;
        }

        if (_FundInReference == null)
        {
            _Snackbar.ShowError("Silakan pilih Fund Tujuan terlebih dahulu!");
            return;
        }

        if (!_TransferForm.BasisValue.HasValue || _TransferForm.BasisValue.Value <= 0)
        {
            _Snackbar.ShowError("Silakan isi nilai pengalihan terlebih dahulu!");
            return;
        }

        // Validasi: Cek apakah kombinasi Fund Keluar dan Fund Tujuan sudah ada di list
        var fundOutId = _FundOutReference.CoreFundId;
        var fundInId = _FundInReference.CoreFundId;
        
        if (_TransferList != null && _TransferList.Count > 0)
        {
            var isDuplicate = _TransferList.Any(x => 
                x.CoreFundId.HasValue && x.CoreFundId.Value == fundOutId &&
                x.CoreFundToId.HasValue && x.CoreFundToId.Value == fundInId);
            
            if (isDuplicate)
            {
                _Snackbar.ShowWarning($"Fund Keluar ({_FundOutReference.FundName}) dan Fund Tujuan ({_FundInReference.Name}) yang Anda inputkan sudah pernah diinput sebelumnya!");
                return;
            }
        }

        // Tentukan Nominal dan Unit berdasarkan Basis Nilai Pengalihan
        decimal nominal = 0;
        decimal unit = 0;
        decimal unitPerusahaan = _FundOutReference.EmployerUnit ?? 0;

        if (_TransferBasis.TransferBasisSelected == TransferValueBaseType.Nominal)
        {
            nominal = _TransferForm.BasisValue.Value;
            // Hitung unit berdasarkan nominal (jika diperlukan)
            if (_FundOutReference.Nav.HasValue && _FundOutReference.Nav.Value > 0)
            {
                unit = nominal / _FundOutReference.Nav.Value;
            }
        }
        else // Unit atau AllUnit
        {
            unit = _TransferForm.BasisValue.Value;
            // Hitung nominal berdasarkan unit
            if (_FundOutReference.Nav.HasValue)
            {
                nominal = unit * _FundOutReference.Nav.Value;
            }
        }

        var newItem = new TransferDataRow
        {
            No = _TransferList.Count > 0 ? _TransferList.Max(x => x.No) + 1 : 1,
            FundOut = _FundOutReference.FundName ?? string.Empty,
            FundIn = _FundInReference.Name ?? string.Empty,
            Nominal = nominal,
            Unit = unit,
            UnitPerusahaan = unitPerusahaan,
            CoreFundId = _FundOutReference.CoreFundId,
            CoreFundToId = _FundInReference.CoreFundId,
            FundOutReference = _FundOutReference,
            FundInReference = _FundInReference
        };

        _TransferList.Add(newItem);

        // Reset form setelah ditambahkan
        _FundOutReference = null;
        _FundInReference = null;
        _TransferForm.BasisValue = null;
        _TransferForm.MaxBasisValue = null;
        _FundFromId = 0;

        StateHasChanged();
    }

    private void EditTransferData(TransferDataRow item)
    {
        if (item == null) return;

        _TransferForm.FundOut = item.FundOut;
        _TransferForm.FundIn = item.FundIn;
        _TransferList.Remove(item);
        StateHasChanged();
    }

    private void DeleteTransferData(TransferDataRow item)
    {
        if (item == null) return;

        _TransferList.Remove(item);
        
        // Re-number items
        for (int i = 0; i < _TransferList.Count; i++)
        {
            _TransferList[i].No = i + 1;
        }

        StateHasChanged();
    }
    #endregion

    #region Validation
    private IEnumerable<string> ValidateMaxLength200(string value)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > 200)
            yield return "Maksimal 200 karakter";
    }

    private IEnumerable<string> ValidateMaxLength50(string value)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > 50)
            yield return "Maksimal 50 karakter";
    }

    private IEnumerable<string> ValidateMaxLength20(string value)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > 20)
            yield return "Maksimal 20 karakter";
    }

    private IEnumerable<string> ValidateMaxLength10(string value)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > 10)
            yield return "Maksimal 10 karakter";
    }

    private IEnumerable<string> ValidateMaxLength5(string value)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > 5)
            yield return "Maksimal 5 karakter";
    }

    private IEnumerable<string> ValidateEmail(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            yield break;

        var emailValidator = new EmailAddressAttribute();
        if (!emailValidator.IsValid(value))
            yield return "Format email tidak valid";
    }
    #endregion

    #region Helper
    private string SplitAddressLine(string address, int maxLength, out string line2, out string line3)
    {
        line2 = string.Empty;
        line3 = string.Empty;

        if (string.IsNullOrEmpty(address))
            return string.Empty;

        if (address.Length <= maxLength)
            return address;

        line2 = address.Substring(maxLength);
        if (line2.Length > maxLength)
        {
            line3 = line2.Substring(maxLength);
            line2 = line2.Substring(0, maxLength);
        }

        return address.Substring(0, maxLength);
    }
    #endregion

    #region Load From Draft
    private async Task LoadDraftIfNeeded()
    {
        if (InvestmentTransferId == Guid.Empty || _IsDataLoaded)
            return;

        // Pastikan _LoggedUser sudah ready sebelum load
        if (_LoggedUser == null)
            return;

        _IsLoading = true;
        StateHasChanged();

        try
        {
            // Load Investment Transfer
            var res = await _InvestmentTransferService.Get(InvestmentTransferId);
            if (!res.Succeeded || res.Data == null)
            {
                _IsLoading = false;
                StateHasChanged();
                return;
            }

            var investmentTransfer = res.Data;

            // Load Investment Transfer Items
            var itemsRes = await _InvestmentTransferItemService.List(new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("investmenttransferid", InvestmentTransferId.ToString())
                },
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            });

            var items = itemsRes.Succeeded && itemsRes.List != null ? itemsRes.List : new List<InvestmentTransferItemResponse>();
            await LoadFromDraft(investmentTransfer, items);
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data: {ex.Message}");
        }
        finally
        {
            _IsLoading = false;
            StateHasChanged();
        }
    }

    public async Task LoadFromDraft(InvestmentTransferResponse investmentTransfer, List<InvestmentTransferItemResponse> items)
    {
        _IsLoading = true;
        StateHasChanged();

        try
        {
            // Pastikan _LoggedUser sudah ready sebelum load
            if (_LoggedUser == null)
            {
                _LoggedUser = await _TokenService.GetUserInfo();
            }
            
            // Set InvestmentTransferId untuk edit mode
            InvestmentTransferId = investmentTransfer.Id;
            // Load Product
            if (investmentTransfer.CoreProductId.HasValue && investmentTransfer.CoreProductId.Value > 0)
            {
                var productRes = await _ProductService.Get(investmentTransfer.CoreProductId.Value);
                if (productRes.Succeeded && productRes.Data != null)
                {
                    _SelectedProduct = productRes.Data;
                }
            }

            // Form Date & Payment Date
            _FormDate = investmentTransfer.FormDate;
            _PaymentDate = investmentTransfer.PaymentDate;

            // Data Pribadi
            _ParticipantData.Name = investmentTransfer.Name ?? string.Empty;
            _ParticipantData.DateOfBirth = investmentTransfer.DateOfBirth;
            _ParticipantData.PlaceOfBirth = investmentTransfer.PlaceOfBirth ?? string.Empty;
            _ParticipantData.ProvinceOfBirth = investmentTransfer.PlaceOfBirthProvince;
            _ParticipantData.Gender = investmentTransfer.Gender;
            _ParticipantData.IdentityNumber = investmentTransfer.IdCardNumber ?? string.Empty;
            _ParticipantData.Religion = investmentTransfer.Religion;
            _ParticipantData.MothersMaidenName = investmentTransfer.MothersMaidenName ?? string.Empty;
            _ParticipantData.Email = investmentTransfer.Email ?? string.Empty;

            // Alamat Lengkap
            _AddressData.Address = CombineAddressLines(
                investmentTransfer.AddressLine1,
                investmentTransfer.AddressLine2,
                investmentTransfer.AddressLine3
            );
            _AddressData.Rt = investmentTransfer.Rt ?? string.Empty;
            _AddressData.Rw = investmentTransfer.Rw ?? string.Empty;
            _AddressData.ZipCode = investmentTransfer.ZipCode ?? string.Empty;
            _AddressData.AddressType = investmentTransfer.AddressType;
            _AddressData.Province = investmentTransfer.Province;
            _AddressData.City = investmentTransfer.Municipal;
            _AddressData.District = investmentTransfer.District;
            _AddressData.SubDistrict = investmentTransfer.UrbanVillage;
            _AddressData.Handphone = investmentTransfer.MobilePhone ?? string.Empty;

            // Basis Pengalihan
            if (Enum.TryParse<TransferValueBaseType>(investmentTransfer.TransferValueBaseType, out var transferBasis))
            {
                _TransferBasis.TransferBasisSelected = transferBasis;
            }
            _TransferBasis.TransferFee = investmentTransfer.TransferFeeAmount;

            // Load Transfer Items
            if (_TransferList == null)
            {
                _TransferList = new List<TransferDataRow>();
            }
            else
            {
                _TransferList.Clear();
            }
            
            // Pastikan items tidak null dan tidak kosong
            if (items == null || items.Count == 0)
            {
                _IsDataLoaded = true;
                await InvokeAsync(StateHasChanged);
                return;
            }
            
            foreach (var item in items.OrderBy(x => x.CreatedAt))
            {
                // Load FundPositionResponse untuk FundOut
                FundPositionResponse fundOutRef = null;
                if (item.CoreFundId.HasValue && item.CoreFundId.Value > 0)
                {
                    var fundPosRes = await _FundPositionService.List(new ListRequest
                    {
                        Start = 1,
                        Length = 1,
                        Filter = new List<FilterRequest>
                        {
                            new FilterRequest("corefundid", item.CoreFundId.Value.ToString()),
                            new FilterRequest("coreparticipantid", _LoggedUser?.CoreParticipantId.ToString() ?? "0")
                        },
                        Sort = new SortRequest("createdat", SortTypeEnum.DESC)
                    });
                    if (fundPosRes.Succeeded && fundPosRes.List != null && fundPosRes.List.Count > 0)
                    {
                        fundOutRef = fundPosRes.List.First();
                    }
                }

                // Load FundResponse untuk FundIn
                FundResponse fundInRef = null;
                if (item.CoreFundToId.HasValue && item.CoreFundToId.Value > 0)
                {
                    // Note: FundService.Get mungkin perlu CoreFundId, perlu dicek
                    // Untuk sementara, kita set null dan user bisa pilih ulang saat edit
                    // Atau bisa query dari FundService.List dengan filter CoreFundId
                }

                var transferRow = new TransferDataRow
                {
                    No = _TransferList.Count + 1,
                    FundOut = item.FundName ?? string.Empty,
                    FundIn = item.FundToName ?? string.Empty,
                    Nominal = item.GrossAmount ?? 0,
                    Unit = item.Unit ?? 0,
                    UnitPerusahaan = item.EmployerUnit ?? 0,
                    CoreFundId = item.CoreFundId,
                    CoreFundToId = item.CoreFundToId,
                    FundOutReference = fundOutRef,
                    FundInReference = fundInRef
                };

                _TransferList.Add(transferRow);
            }

            _IsDataLoaded = true;
            
            // Force StateHasChanged untuk memastikan UI ter-update
            await InvokeAsync(StateHasChanged);
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat draft: {ex.Message}");
        }
        finally
        {
            _IsLoading = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    private string CombineAddressLines(string line1, string line2, string line3)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(line1)) parts.Add(line1);
        if (!string.IsNullOrWhiteSpace(line2)) parts.Add(line2);
        if (!string.IsNullOrWhiteSpace(line3)) parts.Add(line3);
        return string.Join(" ", parts);
    }
    #endregion

    #region Save Data
    public async Task<ObjectResponse<Guid>> SaveData()
    {
        var result = new ObjectResponse<Guid>();
        
        try
        {
            // Validasi
            if (_SelectedProduct == null)
            {
                _Snackbar.ShowError("Silakan pilih Produk terlebih dahulu!");
                result.BadRequest("Produk harus dipilih");
                return result;
            }

            if (_TransferList == null || _TransferList.Count == 0)
            {
                _Snackbar.ShowError("Silakan tambahkan data pengalihan paket investasi terlebih dahulu!");
                result.BadRequest("Data pengalihan paket investasi harus diisi");
                return result;
            }

            // Split Address
            var addressLine1 = string.Empty;
            var addressLine2 = string.Empty;
            var addressLine3 = string.Empty;
            addressLine1 = SplitAddressLine(_AddressData.Address, 200, out addressLine2, out addressLine3);

            // Mapping Request
            var request = new InvestmentTransferRequest
            {
                // Address
                AddressLine1 = addressLine1,
                AddressLine2 = addressLine2,
                AddressLine3 = addressLine3,

                // Authorized Officer (kosong untuk individu mode)
                AuthorizedOfficerName1 = string.Empty,
                AuthorizedOfficerName2 = string.Empty,
                AuthorizedOfficerName3 = string.Empty,
                AuthorizedOfficerPosition1 = string.Empty,
                AuthorizedOfficerPosition2 = string.Empty,
                AuthorizedOfficerPosition3 = string.Empty,

                // Participant & Product
                CoreParticipantId = _LoggedUser?.CoreParticipantId ?? 0,
                CoreProductId = _SelectedProduct?.CoreId,

                // Data Pribadi
                DateOfBirth = _ParticipantData.DateOfBirth,
                Email = _ParticipantData.Email,
                FormDate = _FormDate,
                IdCardNumber = _ParticipantData.IdentityNumber,
                MobilePhone = _AddressData.Handphone,
                MothersMaidenName = _ParticipantData.MothersMaidenName,
                Name = _ParticipantData.Name,
                PaymentDate = _PaymentDate,
                PlaceOfBirth = _ParticipantData.PlaceOfBirth,
                Rt = _AddressData.Rt,
                Rw = _AddressData.Rw,
                TransferFeeAmount = _TransferBasis.TransferFee,
                TransferValueBaseType = _TransferBasis.TransferBasisSelected.ToString(),
                ZipCode = _AddressData.ZipCode,

                // Master Value Codes
                AddressTypeCode = _AddressData.AddressType?.Code ?? string.Empty,
                DistrictCode = _AddressData.District?.Code ?? string.Empty,
                GenderCode = _ParticipantData.Gender?.Code ?? string.Empty,
                MunicipalCode = _AddressData.City?.Code ?? string.Empty,
                PlaceOfBirthProvinceCode = _ParticipantData.ProvinceOfBirth?.Code ?? string.Empty,
                ProvinceCode = _AddressData.Province?.Code ?? string.Empty,
                ReligionCode = _ParticipantData.Religion?.Code ?? string.Empty,
                UrbanVillageCode = _AddressData.SubDistrict?.Code ?? string.Empty,

                // Participant Info dari Login
                ParticipantDocumentNo = _ParticipantInfo?.DocumentNo ?? string.Empty,
                ParticipantId = _LoggedUser?.ParticipantId ?? Guid.Empty,
                ParticipantType = _LoggedUser?.ParticipantType ?? ParticipantType.Individu,

                // DocumentNo - kosongkan, akan di-generate oleh backend
                DocumentNo = string.Empty,

                // Items (InvestmentTransferItem) - akan di-handle di backend dengan delete-insert pattern
                Items = _TransferList.Select(transferItem => new InvestmentTransferItemRequest
                {
                    InvestmentTransferId = Guid.Empty, // Akan di-set di backend
                    CoreFundId = transferItem.CoreFundId,
                    CoreFundToId = transferItem.CoreFundToId,
                    GrossAmount = transferItem.Nominal,
                    Unit = transferItem.Unit,
                    EmployerUnit = transferItem.UnitPerusahaan
                }).ToList()
            };

            Guid investmentTransferId;
            
            // Cek apakah edit mode atau add mode
            if (InvestmentTransferId != Guid.Empty)
            {
                // Edit mode
                var editRes = await _InvestmentTransferService.Edit(InvestmentTransferId, request);
                if (!editRes.Succeeded)
                {
                    _Snackbar.ShowError($"Gagal mengupdate data: {editRes.GetErrorMessage()}");
                    result.Error(editRes.GetErrorMessage(), editRes.Message);
                    return result;
                }
                
                investmentTransferId = InvestmentTransferId;
            }
            else
            {
                // Add mode
                var res = await _InvestmentTransferService.Add(request);
                if (!res.Succeeded || res.Data == Guid.Empty)
                {
                    _Snackbar.ShowError($"Gagal menyimpan data: {res.GetErrorMessage()}");
                    result.Error(res.GetErrorMessage(), res.Message);
                    return result;
                }
                
                investmentTransferId = res.Data;
            }

            result.Data = investmentTransferId;
            result.OK();
            _Snackbar.ShowSuccess(InvestmentTransferId != Guid.Empty ? "Data berhasil diupdate!" : "Data berhasil disimpan!");
            return result;
            
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat menyimpan data: {ex.Message}");
            result.Error(ex.Message, ex.StackTrace);
            return result;
        }
    }
    #endregion

    #endregion
}

public class PihakYangBerwenangDataForm
{
    public string Name1 { get; set; } = string.Empty;
    public string Name2 { get; set; } = string.Empty;
    public string Name3 { get; set; } = string.Empty;
    public string Jabatan1 { get; set; } = string.Empty;
    public string Jabatan2 { get; set; } = string.Empty;
    public string Jabatan3 { get; set; } = string.Empty;
}

public class ParticipantDataForm
{
    public string Name { get; set; } = string.Empty;
    public string NameAlias { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public MasterValueReferenceModel Religion { get; set; }
    public string MothersMaidenName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PlaceOfBirth { get; set; } = string.Empty;
    public MasterValueReferenceModel ProvinceOfBirth { get; set; }
    public MasterValueReferenceModel Gender { get; set; }
    public string IdentityNumber { get; set; } = string.Empty;
}

public class AddressDataForm
{
    public string Address { get; set; } = string.Empty;
    public string Rt { get; set; } = string.Empty;
    public string Rw { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public MasterValueReferenceModel AddressType { get; set; }
    public MasterValueReferenceModel Province { get; set; }
    public MasterValueReferenceModel City { get; set; }
    public MasterValueReferenceModel District { get; set; }
    public MasterValueReferenceModel SubDistrict { get; set; }
    public string Handphone { get; set; } = string.Empty;
}

public class TransferBasisForm
{
    public decimal? TransferFee { get; set; }
    public TransferValueBaseType TransferBasisSelected { get; set; }
}

public class TransferForm
{
    public string FundOut { get; set; }
    public string FundIn { get; set; }
    public decimal? BasisValue { get; set; }
    public decimal? MaxBasisValue { get; set; }
}

public class TransferDataRow
{
    public int No { get; set; }
    public string FundOut { get; set; } = string.Empty;
    public string FundIn { get; set; } = string.Empty;
    public decimal Nominal { get; set; }
    public decimal Unit { get; set; }
    public decimal UnitPerusahaan { get; set; }
    public long? CoreFundId { get; set; } // ID Fund Keluar
    public long? CoreFundToId { get; set; } // ID Fund Tujuan
    public FundPositionResponse FundOutReference { get; set; } // Reference untuk data lengkap
    public FundResponse FundInReference { get; set; } // Reference untuk data lengkap
}
