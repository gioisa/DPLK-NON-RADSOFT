using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using Radsoft.DPLK.Front.Shared.Model;
using System.Collections.Generic;
using static MudBlazor.Colors;

namespace Radsoft.DPLK.Front.App.Client.Pages.PengajuanPensiun.Component;

public partial class FormInformasi : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            produkText = _LoggedUser.ProductCode + " - " + _LoggedUser.ProductName;
            _InfoRequest.CoreParticipantId = 0;
            _InfoRequest.FormDate = DateTime.Now;

            _InfoRequest.RetirementDecreeDate = _RetirementDecreeDate;

            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
            {
                await SetDataParticipant(_LoggedUser.ParticipantId);
            }
            else {
                if (!_LoggedUser.IsPic) {
                    await SetDataParticipantGroupMember(_LoggedUser.GroupParticipantMemberId);
                }
            }

                await GetProduct(_LoggedUser.CoreProductId);
            if (_form.IdBenefitPayment.HasValue)
            {
                _ = GetData();

            }

            StateHasChanged();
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
    private IMapper _Mapper { get; set; }
    [Inject]
    private IProductService _ProductService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IParticipantService _ParticipantService { get; set; }
    [Inject]
    private IPdpsettingService _pdpServices { get; set; }
    [Inject]
    private IBenefitPaymentService _BenefitPaymentService { get; set; }
    [Inject]
    private IGroupParticipantService _GroupParticipantService { get; set; }
    [CascadingParameter]
    private Form _form { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    private MasterValue _PensionBenefitTypeElement;
    private MasterValue _MaritalStatusElement;
    #endregion

    #region Field Data Participant
    private string _Nama = null;
    private string _Email = null;
    private string _NoNpwp = null;
    private string _TglMulaiKerja = null;
    private string _NoKepesertaan = null;
    private string _NamaPerusahaan = null;
    private string _Umur = null;
    private string _MasaKerja = null;
    private string _AlamatLengkap = null;
    private string _Rt = null;
    private string _Rw = null;
    private string _KodePos = null;
    private string _Kelurahan = null;
    private string _Kecamatan = null;
    private string _Kota = null;
    private string _Provinsi = null;
    private string _NoHp = null;
    private string _Telp = null;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;
    private bool _FormIsValid;
    private bool _FormIsLoading;
    private ProductResponse _ProductSelectedItem = null;
    private GroupParticipantMemberResponse _ParticipantGroupMemberReference = null;
    private DateTime? _RetirementDecreeDate = DateTime.Now;

    string produkText;

    private string _ReferenceText = string.Empty;
    private string _ReferenceTextMember = string.Empty;

    private ParticipantInformasiPribadiResponse _ParticipantInfo = null;
    private string _Name = "-";
    private string _DateOfBirth = "-";
    private string _Id = "-";
    private string _IdLabel = "NIP";
    private string _DocumenNo = "-";

    private string _CompanyName = "-";
    private string _CompanyAddress = "-";

    private bool _IsLoading = false;

    private MasterValueReferenceModel _PensionBenefitTypeSelectedItem = null;
    private MasterValueReferenceModel _MaritalStatusSelectedItem = null;

    private BenefitPaymentRequest _InfoRequest = new()
    {
        FormDate = DateTime.Now,
        TransactionDate = DateTime.Now
        //PaymentFirstDate = DateTime.Now,
        //PaymentOfFunds = PaymentOfFunds.None
    };

    private PdpSettingDetailResult _DataPdpSetting = new PdpSettingDetailResult();

    private bool ReadyToSave = true;
    private string SaveErrorMessage = string.Empty;
    #endregion

    #region Method
    private void HitungUmur()
    {
        _InfoRequest.Age = OtherExtension.GetServicePeriod(_form.DateOfBirth, _RetirementDecreeDate.Value).Years;
    }

    private async Task GetPDP()
    {
        try
        {
            var getphdp = await _pdpServices.GetByOrganization(new GetPDPByOrganizationRequest
            {
                OrganizationId = _form.OrganizationId.Value,
                EffectiveDate = DateTime.Now
            });

            if (getphdp.Succeeded)
            {
                _DataPdpSetting = getphdp.Data;
            }
            else
            {
                _Snackbar.ShowError($"Error While PDP :: {getphdp.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error at get PDP :: {ex.Message}");
        }

        StateHasChanged();
    }
    private void TransactionDateChanged(DateTime? value)
    {
        _InfoRequest.TransactionDate = value;
        _form.TransactionDate = value;
        StateHasChanged();

        //_TableFundPosition?.ReloadServerData();
    }

    private int? HitungMasaKerja(DateTime startDate, DateTime endate)
    {
        int result = 0;

        if (_DataPdpSetting.CalculationOfWorkingPeriodType == "Bulan")
        {
            result = OtherExtension.GetServicePeriod(startDate.AddMonths(_DataPdpSetting.CalculationOfWorkingPeriodValue), endate).Years;
        }
        else if (_DataPdpSetting.CalculationOfWorkingPeriodType == "Hari")
        {
            result = OtherExtension.GetServicePeriod(startDate.AddDays(_DataPdpSetting.CalculationOfWorkingPeriodValue), endate).Years;
        }
        else
        {
            result = OtherExtension.GetServicePeriod(startDate, endate).Years;

        }
        return result;
    }

    private void OnTglSKChange(DateTime? value)
    {
        _RetirementDecreeDate = value;
        _InfoRequest.RetirementDecreeDate = value;
        if (_InfoRequest.EffectiveWorkingDate.HasValue)
        {
            var masaKerja = OtherExtension.GetServicePeriod(_InfoRequest.EffectiveWorkingDate.Value, _RetirementDecreeDate.Value);
            _InfoRequest.YearsOfService = masaKerja.Years;
            _form.YearsOfService = _InfoRequest.YearsOfService.Value;

        }
        StateHasChanged();
    }

    

    private async Task ShowDialogReferenceMember()
    {
        var dialogParam = new DialogParameters
        {
            ["Filters"] = new List<FilterRequest>
            {
                new("coregroupparticipantid", $"{_LoggedUser.CoreGroupParticipantId}")
            }
        };
        var dialog = await _DialogService.ShowAsync<DialogParticipantMemberReference>("Pilih Member", dialogParam, DialogWidth.XL);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            OnClearReferenceMember(false);
            var memberData = dialogResult.Data as GroupParticipantMemberResponse;

            await SetDataParticipantGroupMember(memberData.Id);

            StateHasChanged();

            //_ = _Table.ReloadServerData();
        }
    }

    private void ResetHeaderInfo()
    {
        _Name = "-";
        _DateOfBirth = "-";
        _Id = "-";
        _IdLabel = "NIP";
        _DocumenNo = "-";
        StateHasChanged();
    }

    private void OnClearReferenceMember(bool reloadTable)
    {
        _ParticipantGroupMemberReference = null;
        StateHasChanged();
        ResetHeaderInfo();

        //if (reloadTable)
        //    _ = _Table.ReloadServerData();
    }

    private async Task PensionBenefitTypeChanged(MasterValueReferenceModel? value)
    {
        if (value != null)
        {
            _PensionBenefitTypeSelectedItem = value;

            validateBeneficary(value);
        }

        StateHasChanged();
    }

    private void validateBeneficary(MasterValueReferenceModel beneficaryType)
    {
        switch (beneficaryType.Code)
        {
            case "1":
                if (_InfoRequest.Age < _DataPdpSetting.NormalRetirementAge)
                {
                    SaveErrorMessage = $"Usia Pensiun tidak sesuai dengan Usia Pensiun Minimum pada Peraturan Dana Pensiun untuk jenis pensiun ini, harus usia di atas {_DataPdpSetting.NormalRetirementAge} Tahun";
                    ReadyToSave = false;
                    _Snackbar.ShowWarning(SaveErrorMessage);
                }
                else if (_InfoRequest.Age >= _DataPdpSetting.NormalRetirementAge && _InfoRequest.YearsOfService < _DataPdpSetting.MinimumWorkingPeriodforRetirement)
                {
                    SaveErrorMessage = $"Masa kerja tidak sesuai dengan masa kerja minimum pada Peraturan Dana Pensiun untuk jenis pensiun ini,Masa Kerja harus di atas {_DataPdpSetting.MinimumWorkingPeriodforRetirement} Tahun";
                    ReadyToSave = false;
                    _Snackbar.ShowWarning(SaveErrorMessage);
                }
                else
                {
                    ReadyToSave = true;
                    SaveErrorMessage = string.Empty;
                }
                break;
            case "2":
                var isPesertabaru = _InfoRequest.EffectiveWorkingDate.Value <= new DateTime(2023, 01, 12) ? false : true;
                var minimUsia = isPesertabaru ? _DataPdpSetting.EarlyRetirementMinimumAgePOJK60 : _DataPdpSetting.EarlyRetirementMinimumAgePOJK27;

                if (_InfoRequest.Age < minimUsia)
                {
                    SaveErrorMessage = $"Usia Pensiun tidak sesuai dengan Usia Pensiun Minimum pada Peraturan Dana Pensiun untuk jenis pensiun ini , harus usia di atas {minimUsia} Tahun";
                    ReadyToSave = false;
                    _Snackbar.ShowWarning(SaveErrorMessage);
                }
                else if (_InfoRequest.Age >= minimUsia && _InfoRequest.YearsOfService < _DataPdpSetting.MinimumWorkingPeriodforRetirement)
                {
                    SaveErrorMessage = $"Masa kerja tidak sesuai dengan masa kerja minimum pada Peraturan Dana Pensiun untuk jenis pensiun ini , Masa Kerja harus di atas {_DataPdpSetting.MinimumWorkingPeriodforRetirement} Tahun";
                    ReadyToSave = false;
                    _Snackbar.ShowWarning(SaveErrorMessage);
                }
                else
                {
                    ReadyToSave = true;
                    SaveErrorMessage = string.Empty;
                }
                break;
            case "6":
                if (_DataPdpSetting.TypesPensionProgramsAllowed != "All")
                {
                    if (_ProductSelectedItem.Code.Trim().ToLower() != _DataPdpSetting.TypesPensionProgramsAllowed.Trim().ToLower())
                    {
                        SaveErrorMessage = $"Jenis manfaat pensiun tidak tersedia untuk produk yang dipilih Silahkan Pilih Produk {_DataPdpSetting.TypesPensionProgramsAllowed} Untuk Melanjutkan";
                        ReadyToSave = false;
                        _Snackbar.ShowWarning(SaveErrorMessage);
                    }
                    else
                    {
                        ReadyToSave = true;
                        SaveErrorMessage = string.Empty;
                    }
                }
                else
                {
                    ReadyToSave = true;
                    SaveErrorMessage = string.Empty;
                }
                break;
            case "7":
                if ((_InfoRequest.YearsOfService * 12) < _DataPdpSetting.MinimumWorkPeriodforContributionRefund)
                {
                    SaveErrorMessage = $"Masa kerja tidak sesuai dengan masa kerja minimum pada Peraturan dana Pensiun untuk jenis pensiun ini, Masa Kerja harus di atas {_DataPdpSetting.MinimumWorkPeriodforContributionRefund} Tahun";
                    ReadyToSave = false;
                    _Snackbar.ShowWarning(SaveErrorMessage);
                }
                else
                {
                    ReadyToSave = true;
                    SaveErrorMessage = string.Empty;
                }
                break;
            default:
                ReadyToSave = true;
                SaveErrorMessage = string.Empty;
                break;
        }
    }

    private void ProductChanged(ProductResponse value)
    {
        //var formDate = _InfoRequest.FormDate;
        //var transactionDate = _InfoRequest.TransactionDate;
        //var nosk = _InfoRequest.RetirementDecreeNumber ?? string.Empty;
        //DateTime? tanggalPensiun = _RetirementDecreeDate.HasValue ? _RetirementDecreeDate.Value : null;

        //_ProductSelectedItem = value;
        //_form.Product = value;

        //_InfoRequest = new BenefitPaymentRequest();
        //_InfoRequest.FormDate = formDate;
        //_InfoRequest.RetirementDecreeNumber = nosk;
        //_InfoRequest.TransactionDate = transactionDate;
        //_InfoRequest.RetirementDecreeDate = tanggalPensiun;

        //_ReferenceText = string.Empty;
        ////_ParticipantGroupReference = null;
        //_ReferenceTextMember = string.Empty;
        //_ParticipantGroupMemberReference = null;
        //StateHasChanged();

        //_TableFundPosition?.ReloadServerData();
    }

    private async Task<IEnumerable<ProductResponse>> SearchProduct(string value, CancellationToken cancellationToken)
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
                    new FilterRequest("participanttype2", _LoggedUser.ParticipantType.ToString())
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

    private async Task SetDataParticipant(Guid participantId) {
        ParticipantInformasiPribadiResponse result = new();
        try
        {
            var res = await _ParticipantService.InformasiPribadiGet(participantId);
            _form.SetLoading(true);
            if (res.Succeeded)
            {
                result = res.Data;

                _Nama = result.Info.Name;
                _Email = result.Info.Email;
                _NoNpwp = result.Info.Tin;
                _TglMulaiKerja = result.Info.EffectiveWorkingDate?.ToString("dd MM yyyy") ?? "-";
                _NoKepesertaan = "-";
                _NamaPerusahaan = result.Info.CompanyName;
                _Umur = result.Info.DateOfBirth.HasValue ? RangeTime(result.Info.DateOfBirth.Value).ToString() : "-";
                _MasaKerja = result.Info.EffectiveWorkingDate.HasValue ? RangeTime(result.Info.EffectiveWorkingDate.Value).ToString() : "-";
                _AlamatLengkap = result.AddressIdentitas.AddressLine1;
                _Rt = result.AddressIdentitas.Rt;
                _Rw = result.AddressIdentitas.Rw;
                _KodePos = result.AddressIdentitas.ZipCode;
                _Kelurahan = result.AddressIdentitas.UrbanVillage?.Value;
                _Kecamatan = result.AddressIdentitas.District?.Value;
                _Kota = result.AddressIdentitas.Municipal?.Value;
                _Provinsi = result.AddressIdentitas.Province?.Value;
                _NoHp = result.Info.MobilePhone;
                _Telp = "-";

                _form.OrganizationId = result.Info.CoreOrganizationId;
                _form.IdParticipant = result.Info.CoreParticipantId.Value;
                _form.IdParticipantGuid = result.Info.Id;
                _form.DateOfBirth = result.Info.DateOfBirth.Value;
                _form.ParticipantDocumentNo = result.Info.DocumentNo;
                _form.EffectiveWorkingDate = result.Info.EffectiveWorkingDate.ToDateOnly().Value;
                _form.ParticipantDocumentNo = result.Info.DocumentNo;
                _form.GradeId = result.Info.Grade?.Id;
                _form.GradeCode = result.Info.Grade?.Code;
                _form.PositionId = result.Info.Position?.Id;
                _form.PositionCode = result.Info.Position?.Code;

                _InfoRequest.AddressLine = result.AddressIdentitas.AddressLine1;
                _InfoRequest.Tin = result.Info.Tin;
                _InfoRequest.CoreParticipantId = result.Info.CoreParticipantId.Value;
                _InfoRequest.UrbanVillage = result.AddressIdentitas?.UrbanVillage?.Value;
                _InfoRequest.District = result.AddressIdentitas?.District?.Value;
                _InfoRequest.Province = result.AddressIdentitas?.Province?.Value;
                _InfoRequest.Municipal = result.AddressIdentitas?.Municipal?.Value;
                _InfoRequest.ZipCode = result.AddressIdentitas?.ZipCode;
                _InfoRequest.Email = result.Info.Email;
                _InfoRequest.Name = result.Info.Name;
                _InfoRequest.MobilePhone = result.Info.MobilePhone;
                _InfoRequest.Rt = result.AddressIdentitas?.Rt;
                _InfoRequest.Rw = result.AddressIdentitas?.Rw;

                _InfoRequest.EffectiveWorkingDate = result.Info.EffectiveWorkingDate;



                _ReferenceText = $"{result.Info.DocumentNo} - {result.Info.Name}";

                if (_form.IdBenefitPayment.HasValue)
                {
                    var getPreviusPayment = await _BenefitPaymentService.Get(_LoggedUser.CoreParticipantId, _LoggedUser.ParticipantType.ToString());
                    _InfoRequest.PreviousRetirementType = getPreviusPayment.Data != null ? $"{getPreviusPayment.Data.PensionBenefitType.Value}" : "Pengajuan Pertama";
                }

                //_TableFundPosition?.ReloadServerData();


                //_form.GradeId = result.Info?.Grade?.Code;
                //_form.PositionId = _ParticipantIndividuReference?.Position?.Code;

                HitungUmur();

                _InfoRequest.YearsOfService = HitungMasaKerja(result.Info.EffectiveWorkingDate.Value, _InfoRequest.RetirementDecreeDate.Value);
                _form.YearsOfService = _InfoRequest.YearsOfService.Value;

                await GetPDP();


            }
            else
                _Snackbar.ShowError($"Something went wrong while request at informasi pribadi get :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at informasi pribadu get :: {ex.Message}");
        }
        finally {
            _form.SetLoading(false);
        }
    }

    private async Task SetDataParticipantGroupMember(Guid participantMemberId)
    {
        _form.SetLoading(true);
        try
        {
            var res = await _GroupParticipantService.MemberDetail(participantMemberId);

            _ParticipantGroupMemberReference = res.Data;

            var objString = JsonSerializer.Serialize(res.Data);
            Console.WriteLine("cek ini bang {0}", objString);

            if (res.Succeeded)
            {
                _Nama = _ParticipantGroupMemberReference.Name;
                _Email = _ParticipantGroupMemberReference.Email;
                _NoNpwp = _ParticipantGroupMemberReference.Tin;
                _TglMulaiKerja = _ParticipantGroupMemberReference.EffectiveWorkingDate?.ToString("dd MM yyyy") ?? "-";
                _NoKepesertaan = "-";
                _NamaPerusahaan = "-";
                _Umur = _ParticipantGroupMemberReference.DateOfBirth.HasValue ? RangeTime(_ParticipantGroupMemberReference.DateOfBirth.Value).ToString() : "-";
                _MasaKerja = _ParticipantGroupMemberReference.EffectiveWorkingDate.HasValue ? RangeTime(_ParticipantGroupMemberReference.EffectiveWorkingDate.Value).ToString() : "-";
                _AlamatLengkap = _ParticipantGroupMemberReference.AddressLine1;
                _Rt = _ParticipantGroupMemberReference.Rt;
                _Rw = _ParticipantGroupMemberReference.Rw;
                _KodePos = _ParticipantGroupMemberReference.ZipCode;
                _Kelurahan = _ParticipantGroupMemberReference.UrbanVillage?.Value;
                _Kecamatan = _ParticipantGroupMemberReference.District?.Value;
                _Kota = _ParticipantGroupMemberReference.Municipal?.Value;
                _Provinsi = _ParticipantGroupMemberReference.Province?.Value;
                _NoHp = _ParticipantGroupMemberReference.MobilePhone;
                _Telp = "-";

                _form.IdParticipant = _ParticipantGroupMemberReference.CoreGroupParticipantMemberId.Value;
                _form.ParticipantDocumentNo = _ParticipantGroupMemberReference.DocumentNo;
                _ReferenceTextMember = $"{_ParticipantGroupMemberReference.DocumentNo} - {_ParticipantGroupMemberReference.Name}";

                _InfoRequest.Name = _ParticipantGroupMemberReference.Name;
                //_InfoRequest.AddressLine = _ParticipantGroupMemberReference.DocumentNo;
                _InfoRequest.Tin = _ParticipantGroupMemberReference.Tin;
                _InfoRequest.EmployerName = _ParticipantGroupMemberReference.Name;
                _InfoRequest.Email = _ParticipantGroupMemberReference.Email;
                _InfoRequest.AddressLine = _ParticipantGroupMemberReference.AddressLine1;
                _InfoRequest.Rt = _ParticipantGroupMemberReference.Rt;
                _InfoRequest.Rw = _ParticipantGroupMemberReference.Rw;
                _InfoRequest.ZipCode = _ParticipantGroupMemberReference.ZipCode;
                _InfoRequest.Province = _ParticipantGroupMemberReference.Province.Value;
                _InfoRequest.Municipal = _ParticipantGroupMemberReference.Municipal.Value;
                _InfoRequest.District = _ParticipantGroupMemberReference.District.Value;
                _InfoRequest.UrbanVillage = _ParticipantGroupMemberReference.UrbanVillage.Value;
                _InfoRequest.MobilePhone = _ParticipantGroupMemberReference.MobilePhone;
                _InfoRequest.EffectiveWorkingDate = _ParticipantGroupMemberReference.EffectiveWorkingDate;
                _form.EffectiveWorkingDate = _InfoRequest.EffectiveWorkingDate.HasValue ? _InfoRequest.EffectiveWorkingDate.Value.ToDateOnly() : null;
                _form.GradeId = _ParticipantGroupMemberReference?.Grade?.Id;
                _form.GradeCode = _ParticipantGroupMemberReference?.Grade?.Code;
                _form.PositionId = _ParticipantGroupMemberReference?.Position?.Id;
                _form.PositionCode = _ParticipantGroupMemberReference?.Position?.Code;

                _form.OrganizationId = _ParticipantGroupMemberReference.CoreOrganizationId;
                _form.DateOfBirth = _ParticipantGroupMemberReference.DateOfBirth.Value;

                //_InfoRequest.YearsOfService = HitungMasaKerja(_ParticipantGroupMemberReference.EffectiveWorkingDate.Value, _InfoRequest.RetirementDecreeDate.Value);
                //_form.YearsOfService = _InfoRequest.YearsOfService.Value;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at informasi pribadi get :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at informasi pribadu get :: {ex.Message}");
        }
        finally {
            _form.SetLoading(false);
        }

        _form.IdParticipant = _ParticipantGroupMemberReference.CoreGroupParticipantMemberId.Value;
        _form.DateOfBirth = _ParticipantGroupMemberReference.DateOfBirth.Value;
        _InfoRequest.CoreParticipantId = _ParticipantGroupMemberReference.CoreGroupParticipantMemberId.Value;
    }

    private static int RangeTime(DateTime date)
    {
        var today = DateTime.Today;
        int umur = today.Year - date.Year;

        if (date.Date > today.AddYears(-umur))
            umur--;

        return umur;
    }

    private async Task GetData()
    {
        _form.SetLoading(true);

        try
        {
            var res = await _BenefitPaymentService.Get(_form.IdBenefitPayment.Value);
            if (res.Succeeded)
            {
                _InfoRequest = _Mapper.Map<BenefitPaymentRequest>(res.Data);

                _ = GetProduct(res.Data.CoreProductId ?? 0);

                _PensionBenefitTypeSelectedItem = res.Data.PensionBenefitType;
                //_InfoMartialStatusSelectedItem = res.Data.ActuarialParticipantType;
                _RetirementDecreeDate = res.Data.RetirementDecreeDate.Value;

                _form.IdParticipant = res.Data.CoreParticipantId ?? 0;
                //_form.ParticipantDocumentNo = res.Data.ParticipantDocumentNo;
                _form.CodePensionBenefitType = res.Data.PensionBenefitType.Code;
                //_form.CodeActuarialParticipantType = res.Data.ActuarialParticipantType.Code;
                _form.TransactionDate = res.Data.TransactionDate;
                _form.OldTransactionDate = res.Data.TransactionDate;
                _form.EffectiveWorkingDate = res.Data.EffectiveWorkingDate.Value.ToDateOnly();
                _form.YearsOfService = res.Data.YearsOfService ?? 0;
                //_form.OrganizationId = _InfoRequest.
                //_form.DateOfBirth = res.Data.D.Value;
                _form.IdBenefitPayment = res.Data.Id;
                _form.RetirementDecreeDate = res.Data.RetirementDecreeDate.Value.ToDateOnly();

                HitungUmur();

                //PaymentOfFundsChanged(res.Data.PaymentOfFunds);
                //PaymentOfFundsTypeChanged(res.Data.PaymentPercent.HasValue);

                //_InfoRequest.PaymentAmount = res.Data.PaymentAmount;
                //_InfoRequest.PaymentPercent = res.Data.PaymentPercent;

                //_TableFundPosition?.ReloadServerData();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData :: {ex.Message}");
        }

        _ = GetPDP();

        _form.SetLoading(false);
    }

    private async Task GetProduct(long id)
    {
        try
        {

            var res = await _ProductService.Get(id);
            if (res.Succeeded)
            {
                _ProductSelectedItem = res.Data;
                _form.Product = res.Data;
                _InfoRequest.CoreProductId = id;
                StateHasChanged();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetProduct :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetProduct :: {ex.Message}");
        }
    }

    public async Task<StatusResponse> Save()
    {
        var result = new StatusResponse();

        await _Form.Validate();
        if (!_FormIsValid)
        {
            _Snackbar.ShowWarning("Ada Beberapa Field Yang Belum Terisi!");
            return result;
        }

        if (!await _DialogService.Confirm())
            return result;

        _form.SetLoading(true);

        _InfoRequest.PensionBenefitTypeCode = _PensionBenefitTypeSelectedItem.Code;
        _InfoRequest.ParticipantType = _LoggedUser.ParticipantType;
        _InfoRequest.RetirementDecreeDate = _RetirementDecreeDate.HasValue ? _RetirementDecreeDate.Value : null;

        _form.CodePensionBenefitType = _InfoRequest.PensionBenefitTypeCode;
        _form.TransactionDate = _InfoRequest.TransactionDate;
        _form.YearsOfService = _InfoRequest.YearsOfService ?? 0;
        _form.EffectiveWorkingDate = _InfoRequest.EffectiveWorkingDate?.ToDateOnly() ?? null;

        ObjectResponse<Guid> res = new();
        if (!_form.IdBenefitPayment.HasValue)
        {
            _InfoRequest.CoreParticipantId = _form.IdParticipant;
            var insert = await _BenefitPaymentService.Add(_InfoRequest);

            res.Code = insert.Code;
            res.Message = insert.Message;
            res.Succeeded = insert.Succeeded;

            _form.IdBenefitPayment = insert.Data;

            if (res != null && res.Succeeded)
            {
                _Snackbar.ShowSuccess($"Tambah Berhasil.");

                result = res;
            }
        }
        else
        {
            var update = await _BenefitPaymentService.Edit(_form.IdBenefitPayment.Value, _InfoRequest);

            res.Code = update.Code;
            res.Message = update.Message;
            res.Succeeded = update.Succeeded;

            if (res != null && res.Succeeded)
            {
                _Snackbar.ShowSuccess($"Ubah Berhasil.");

                result = res;
            }
        }

        if (res != null && res.Succeeded)
        {

        }
        else if (res != null && !res.Succeeded && res.Code == 400)
            _ = _DialogService.ShowError(message: res.GetErrorMessage());
        else if (res != null && !res.Succeeded)
            _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        else if (res == null)
            _Snackbar.ShowError("Something Went Wrong! Response is Null!");
        try
        {

            
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Save :: {ex.Message}");
        }

        _form.SetLoading(false);

        return result;
    }
    #endregion
}
