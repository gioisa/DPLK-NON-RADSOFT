using Microsoft.AspNetCore.Components.Forms;
using Radsoft.DPLK.Front.Shared.Model;
using System.Globalization;
using System.Net;
using System.Threading.Tasks.Sources;

namespace Radsoft.DPLK.Front.App.Client.Pages.PengajuanPensiun.Component;

public partial class FormPenerimaPembayaranManfaat : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();

            _ = GetPtkpStatus();
            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
            {
                _ = GetBenficaryParticipant();
            }
            else
            {
                _ = GetBenficaryMemberParticipant();
            }

            await GetPDP();

            if (_form.IdBenefitPayment.HasValue)
            {
                if (_LoggedUser.ParticipantType == ParticipantType.Group)
                {
                    _ = SetRekeningInformasi();
                }
                else if (_LoggedUser.ParticipantType == ParticipantType.Individu)
                {
                    _ = GetData();
                }
            }

            if (_LoggedUser.CoreProductId == 2)
            {
                if (_form.IdBenefitPaymentBeneficiary.HasValue)
                {

                    if (_form.TransactionDate != _form.OldTransactionDate)
                    {
                        _ = CalculatedAccumulatedContribution(_form.TransactionDate.ToDateOnly());
                    }

                    _InfoRequest.LengthOfServiceYears = _form.YearsOfService;

                }
                else
                {
                    _ = CalculatedAccumulatedContribution(_form.TransactionDate.ToDateOnly());
                }
            }

            if (_form.IdBenefitPaymentBeneficiary.HasValue)
            {
                if (_LoggedUser.CoreProductId != 2)
                {
                    _ = GetPHDP();
                    _ = GetActuaria();
                    getPotonganPensiun();
                }
            }
            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IMapper _Mapper { get; set; }
    [Inject]
    private IParticipantService _participantService { get; set; }
    [Inject]
    private IGroupParticipantService _groupParticipantService { get; set; }
    [Inject]
    private ITaxSettingService _TaxSettingServices { get; set; }
    [Inject]
    private IPdpsettingService _pdpServices { get; set; }
    [Inject]
    private IFundPositionService _FundPositionService { get; set; }
    [Inject]
    private IPhDpsettingService _PhdpServices { get; set; }
    [Inject]
    private IBenefitPaymentService _BenefitPaymentService { get; set; }
    [Inject]
    private IBenefitPaymentBeneficiaryService _BenefitPaymentBeneficiaryService { get; set; }
    [Inject]
    private IActuarialService _ActuarialService { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [CascadingParameter]
    private Form _form { get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
    private MasterValue _AddressKantorProvinceElement;
    private MasterValue _AddressKantorCityElement;
    private MasterValue _AddressKantorDistrictElement;
    private MasterValue _AddressKantorVillageElement;

    //private Bank _bankElement;
    //private BankBranch _bankBranchElement;
    private MudDataGrid<TableRowWrapper<FundPositionResponse>> _TableFundPosition;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = new();
    private bool _FormIsValid;
    private bool _FormIsLoading;
    public CultureInfo _Culture_id = CultureInfo.GetCultureInfo("id-ID");
    private BenefitPaymentBeneficiaryRequest _InfoRequest = new BenefitPaymentBeneficiaryRequest();
    private List<ParticipantBeneficiaryResponse> BeneficaryParticipant = [];
    private List<ParticipantBeneficiaryResponse> AllBeneficaryParticipant = [];
    private List<MasterValueReferenceModel> BeneficiaryRelation = [];
    private DateTime? _RetirementDecreeDate = DateTime.Now;

    string _ReferenceAkunBankText = string.Empty;

    private string _ReferenceInsuranceCompanyText = string.Empty;
    private bool _BenficaryIsLoading;
    private bool _statusPtkpIsLoading;
    private bool _AccumulatedIsLoading;
    private decimal? _PotonganPensiun = 0;

    private DateTime? _FundPositionDate = null;
    private MasterValueReferenceModel? _InfoBeneficiaryRelationSelectedItem = null;
    private ParticipantBeneficiaryResponse? _BeneficiarySelectedItem = null;
    private List<PtkpstatusSettingResponse> _listPtkpStatus = new();
    private PtkpstatusSettingResponse? _PtkpStatusSelectedItem = null;
    private bool _TableFundPositionIsLoading = false;

    private PdpSettingDetailResult _DataPdpSetting = new PdpSettingDetailResult();
    string AnnuityAccountNumber = string.Empty;
    string AnnuityBankName = string.Empty;
    string AnnuityBankBranch = string.Empty;

    bool _DataSameAsParticipant = false;

    private CashRefResponse _CashRefSelectedItem = null;
    #endregion

    #region Additional Data

    public Dictionary<string, string> PaymentMethodTypeItemList = new Dictionary<string, string>()
        {
            {PaymentMethodType.LumpsumAndPeriodic.ToString(),"Pembayaran Sekaligus & Berkala " },
            {PaymentMethodType.LumpSum.ToString(),"Pembayaran Sekaligus" },
            {PaymentMethodType.Periodic.ToString(),"Pembayaran Berkala"}
        };

    public Dictionary<string, string> PeriodictPaymentTypeItemList = new Dictionary<string, string>()
        {
            {PeriodicPaymentType.DanaPensiun.ToString(),"Berkala Oleh Dana Pensiun" },
            {PeriodicPaymentType.Anuitas.ToString(),"Anuitas" }
        };

    #endregion

    #region Method
    private async Task GetPtkpStatus()
    {

        _statusPtkpIsLoading = true;
        StateHasChanged();

        try
        {
            var param = new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter =
                    [
                    ],
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            var getPtkp = await _TaxSettingServices.PtkpStatusSettingList(param);

            if (getPtkp.Succeeded)
            {
                _listPtkpStatus = getPtkp.List;

                if (_form.IdBenefitPayment.HasValue && _InfoRequest.PtkpstatusId != 0)
                {
                    _PtkpStatusSelectedItem = getPtkp.List.Where(a => a.CorePtkpstatusSettingId == _InfoRequest.PtkpstatusId).FirstOrDefault();
                }
            }
            else
            {
                _Snackbar.ShowError($"Error While Request PTKP :: {getPtkp.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error at get Status :: {ex.Message}");
        }
        _statusPtkpIsLoading = false;
        StateHasChanged();
    }

    private async Task GetPHDP()
    {
        try
        {
            if (!string.IsNullOrEmpty(_form.GradeCode) && !string.IsNullOrEmpty(_form.PositionCode))
            {
                var param = new ListRequest
                {
                    Start = 1,
                    Length = 100,
                    Filter =
                    [
                        new FilterRequest("organizationid", _form.OrganizationId.ToString()),
                            new FilterRequest("mvgrade", _form.GradeCode),
                            new FilterRequest("mvposition", _form.PositionCode),
                            new FilterRequest("status", StatusApproval.Approved.ToString())
                    ],
                    Sort = new SortRequest("createdat", SortTypeEnum.DESC)
                };
                var getphdp = await _PhdpServices.List(param);

                if (getphdp.Succeeded)
                {
                    if (getphdp.List.Any())
                    {
                        _InfoRequest.PhDp = Math.Round(getphdp.List.FirstOrDefault()?.Phdp ?? 0, 2);
                        OnPHDPChange();
                    }
                }
                else
                {
                    _Snackbar.ShowError($"Error While phdp :: {getphdp.GetErrorMessage()}");
                }
            }
        }
        catch (Exception ex)
        {
            //_Snackbar.ShowError($"Error at get phdp :: {ex.Message}");
        }

        _InfoRequest.LengthOfServiceYears = _form.YearsOfService;
        _InfoRequest.EmploymentStartDate = _form.EffectiveWorkingDate.ToDateTime(TimeOnly.MinValue);

        StateHasChanged();
    }

    private async Task GetPDP()
    {

        try
        {
            var getpdp = await _pdpServices.GetByOrganization(new GetPDPByOrganizationRequest
            {
                OrganizationId = _form.OrganizationId.Value,
                EffectiveDate = DateTime.Now
            });

            if (getpdp.Succeeded)
            {
                _DataPdpSetting = getpdp.Data;
            }
            else
            {
                _Snackbar.ShowError($"Error While PDP :: {getpdp.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error at get PDP :: {ex.Message}");
        }

        StateHasChanged();
    }

    private void getPotonganPensiun()
    {
        switch (_form.CodePensionBenefitType)
        {
            case "2":
                _InfoRequest.LumpSumPensionDeduction = _DataPdpSetting?.EarlyRetirementPenalty > 0 ? 100 - _DataPdpSetting?.EarlyRetirementPenalty : 0;
                _InfoRequest.PeriodicPensionDeduction = _DataPdpSetting?.EarlyRetirementPenalty > 0 ? 100 - _DataPdpSetting?.EarlyRetirementPenalty : 0;
                break;
            case "3":
                _InfoRequest.LumpSumPensionDeduction = _DataPdpSetting?.MinimumWithdrawalLumpSumWidower > 0 ? 100 - _DataPdpSetting?.MinimumWithdrawalLumpSumWidower : 0;
                _InfoRequest.PeriodicPensionDeduction = _DataPdpSetting?.MinimumWithdrawalLumpSumWidower > 0 ? 100 - _DataPdpSetting?.MinimumWithdrawalLumpSumWidower : 0;
                break;
            case "4":
                _InfoRequest.LumpSumPensionDeduction = _DataPdpSetting?.MinimumWithdrawalLumpSumChild > 0 ? 100 - _DataPdpSetting?.MinimumWithdrawalLumpSumChild : 0;
                _InfoRequest.PeriodicPensionDeduction = _DataPdpSetting?.MinimumWithdrawalLumpSumChild > 0 ? 100 - _DataPdpSetting?.MinimumWithdrawalLumpSumChild : 0;
                break;
            case "6":
                _InfoRequest.LumpSumPensionDeduction = _DataPdpSetting?.DisabilitiesPenaltyValue > 0 ? 100 - _DataPdpSetting?.DisabilitiesPenaltyValue : 0;
                _InfoRequest.PeriodicPensionDeduction = _DataPdpSetting?.DisabilitiesPenaltyValue > 0 ? 100 - _DataPdpSetting?.DisabilitiesPenaltyValue : 0;
                break;
            case "7":
                _InfoRequest.LumpSumPensionDeduction = _DataPdpSetting?.PenaltyforContributionRefund > 0 ? 100 - _DataPdpSetting?.PenaltyforContributionRefund : 0;
                _InfoRequest.PeriodicPensionDeduction = _DataPdpSetting?.PenaltyforContributionRefund > 0 ? 100 - _DataPdpSetting?.PenaltyforContributionRefund : 0;
                break;
            default:
                _InfoRequest.LumpSumPensionDeduction = 0;
                _InfoRequest.PeriodicPensionDeduction = 0;
                break;
        }

        _PotonganPensiun = _InfoRequest.LumpSumPensionDeduction;

        if (_InfoRequest.PaymentMethodType == PaymentMethodType.LumpsumAndPeriodic.ToString() || _InfoRequest.PaymentMethodType == PaymentMethodType.Periodic.ToString())
        {
            _InfoRequest.TotalLumpSumPensionBenefit = _InfoRequest.LumpSumAmount - ((_InfoRequest.LumpSumAmount * _InfoRequest.LumpSumPensionDeduction) / 100);
            _InfoRequest.TotalPeriodicPensionBenefit = _InfoRequest.PeriodicAmountPerMonth - ((_InfoRequest.PeriodicAmountPerMonth * _InfoRequest.PeriodicPensionDeduction) / 100);
        }
        StateHasChanged();
    }

    private void OnPeriodicPotonganManfaatChange()
    {
        if (_InfoRequest.PeriodicPensionDeduction > _PotonganPensiun)
        {
            _Snackbar.ShowWarning($"Total Manfaat Pensiun melebihi batas maksimal pada Peraturan Dana Pensiun untuk jenis manfaat pensiun ini");
            return;
        }

        _InfoRequest.TotalPeriodicPensionBenefit = _InfoRequest.PeriodicAmountPerMonth - (_InfoRequest.PeriodicAmountPerMonth * _InfoRequest.PeriodicPensionDeduction / 100);
        StateHasChanged();
    }

    private void OnLumpSumPotonganManfaatChange()
    {

        if (_InfoRequest.LumpSumPensionDeduction > _PotonganPensiun)
        {
            _Snackbar.ShowWarning($"Total Manfaat Pensiun melebihi batas maksimal pada Peraturan Dana Pensiun untuk jenis manfaat pensiun ini");
            return;
        }

        _InfoRequest.TotalLumpSumPensionBenefit = _InfoRequest.LumpSumAmount - (_InfoRequest.LumpSumAmount * _InfoRequest.LumpSumPensionDeduction / 100);
        StateHasChanged();
    }

    private async Task GetActuaria()
    {

        try
        {
            var umurPeserta = OtherExtension.GetServicePeriod(_form.DateOfBirth, _form.RetirementDecreeDate.ToDateTime(new TimeOnly()));
            var param = new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter =
                [
                    new FilterRequest("mvactuarialparticipanttype", _form.CodeActuarialParticipantType),
                        new FilterRequest("status", StatusApproval.Approved.ToString()),
                        new FilterRequest("year", umurPeserta.Years.ToString())
                ],
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            var getActuarial = await _ActuarialService.List(param);

            if (getActuarial.Succeeded)
            {
                if (getActuarial.List.Any())
                {
                    var acturialFaktorsekarang = new ActuarialResponse();
                    var acturialNilaiSekaligus = new ActuarialResponse();
                    var faktorsekarang = getActuarial.List.Where(p => p.ActuarialType.Code == "2").ToList();
                    if (faktorsekarang.Count > 1 && faktorsekarang.Any(p => p.Month == umurPeserta.Months))
                    {
                        acturialFaktorsekarang = faktorsekarang.Where(p => p.Month == umurPeserta.Months).FirstOrDefault();
                    }
                    else
                    {
                        acturialFaktorsekarang = faktorsekarang.FirstOrDefault();
                    }

                    var sejaligus = getActuarial.List.Where(p => p.ActuarialType.Code == "1").ToList();
                    if (sejaligus.Count > 1 && sejaligus.Any(p => p.Month == umurPeserta.Months))
                    {
                        acturialNilaiSekaligus = sejaligus.Where(p => p.Month == umurPeserta.Months).FirstOrDefault();
                    }
                    else
                    {
                        acturialNilaiSekaligus = sejaligus.FirstOrDefault();
                    }

                    _InfoRequest.CurrentFactor = acturialFaktorsekarang?.Value;
                    _InfoRequest.LumpSumFactor = acturialNilaiSekaligus?.Value;
                }
            }
            else
            {
                _Snackbar.ShowError($"Error While Actuarial :: {getActuarial.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error at get PDP :: {ex.Message}");
        }

        //dari pdp
        _InfoRequest.PaymentPeriodMonths = _DataPdpSetting?.MinimumWorkingPeriodforPartialPayment;
        _InfoRequest.RewardFactor = _DataPdpSetting?.RewardFactorPercentage;
        StateHasChanged();
    }

    private void OnLumpSumPercentChnage()
    {
        if (_InfoRequest.PaymentMethodType == PaymentMethodType.LumpsumAndPeriodic.ToString())
        {
            var sumLumpsum = 100 - _InfoRequest.LumpSumPercentage;
            _InfoRequest.PeriodicPercentage = sumLumpsum;
            StateHasChanged();
        }
        if (_LoggedUser.CoreProductId == 2)
        {
            _InfoRequest.LumpSumAmount = _InfoRequest.TotalPensionBenefit * (_InfoRequest.LumpSumPercentage / 100);
            _InfoRequest.PeriodicAmountPerMonth = _InfoRequest.TotalPensionBenefit * (_InfoRequest.PeriodicPercentage / 100);
        }
        else
        {
            HitungTotalNilaiProyeksiLangsung();
            HitungTotalNilaiProyeksiPeridok();
        }

        StateHasChanged();
    }

    private void HitungTotalNilaiProyeksiLangsung()
    {
        var persentase = (_InfoRequest.LumpSumPercentage / 100);
        var totallumpSumAmount = _InfoRequest.RewardFactor == 0 ? persentase * _InfoRequest.CurrentFactor * _InfoRequest.LumpSumFactor * _InfoRequest.PhDp * _form.YearsOfService : persentase * (_InfoRequest.RewardFactor / 100) * _InfoRequest.CurrentFactor * _InfoRequest.PhDp * _InfoRequest.LumpSumFactor * _form.YearsOfService;
        _InfoRequest.LumpSumAmount = totallumpSumAmount;
        _InfoRequest.TotalLumpSumPensionBenefit = _InfoRequest.LumpSumAmount - (_InfoRequest.LumpSumAmount * _InfoRequest.LumpSumPensionDeduction / 100);

    }

    private void HitungTotalNilaiProyeksiPeridok()
    {
        var totalPeriodicAmount = _InfoRequest.RewardFactor == 0 ? _InfoRequest.CurrentFactor * _InfoRequest.PhDp * _form.YearsOfService : (_InfoRequest.RewardFactor / 100) * _InfoRequest.CurrentFactor * _InfoRequest.PhDp * _form.YearsOfService;
        _InfoRequest.PeriodicAmountPerMonth = totalPeriodicAmount * (_InfoRequest.PeriodicPercentage / 100);
        _InfoRequest.TotalPeriodicPensionBenefit = _InfoRequest.PeriodicAmountPerMonth - (_InfoRequest.PeriodicAmountPerMonth * _InfoRequest.PeriodicPensionDeduction / 100);

    }

    private void OnPeriodicPercentChange()
    {
        if (_InfoRequest.PaymentMethodType == PaymentMethodType.LumpsumAndPeriodic.ToString())
        {
            var sumLumpsum = 100 - _InfoRequest.PeriodicPercentage;
            _InfoRequest.LumpSumPercentage = sumLumpsum;
            StateHasChanged();
        }

        if (_LoggedUser.CoreProductId == 2)
        {
            _InfoRequest.LumpSumAmount = _InfoRequest.TotalPensionBenefit * (_InfoRequest.LumpSumPercentage / 100);
            _InfoRequest.PeriodicAmountPerMonth = _InfoRequest.TotalPensionBenefit * (_InfoRequest.PeriodicPercentage / 100);
        }
        else
        {
            HitungTotalNilaiProyeksiLangsung();
            HitungTotalNilaiProyeksiPeridok();
        }

        StateHasChanged();
    }

    private void OnChangeMonth()
    {
        _InfoRequest.MonthlyPensionBenefit = _InfoRequest.PaymentPeriodMonths > 0 ? _InfoRequest.PeriodicAmountPerMonth / _InfoRequest.PaymentPeriodMonths : 0;
        StateHasChanged();
    }

    private void OnPembayaranBerkalaChange(string value)
    {
        _InfoRequest.PeriodicPaymentType = value;

        if (value == PeriodicPaymentType.DanaPensiun.ToString())
        {
            _InfoRequest.PaymentPeriodMonths = _DataPdpSetting?.MonthlyPeriodicPayment;
        }
        else
        {
            _InfoRequest.PaymentPeriodMonths = _DataPdpSetting?.MonthlyAnnuityPeriodicPayment;
        }

        StateHasChanged();

        if (_LoggedUser.CoreProductId == 2)
        {
            OnChangeMonth();
        }
    }

    private void OnPHDPChange()
    {
        CheckPhdp();
        _InfoRequest.LumpSumPercentage = 20;
        OnLumpSumPercentChnage();
    }

    private void OnPaymentMethodeChange(string type)
    {
        if (_LoggedUser.CoreProductId == 2)
        {
            switch (type)
            {
                case nameof(PaymentMethodType.LumpSum):
                    _InfoRequest.LumpSumPercentage = 0;
                    _InfoRequest.PeriodicPercentage = null;
                    _InfoRequest.PeriodicAmountPerMonth = 0;
                    _InfoRequest.PeriodicPensionDeduction = 0;
                    _InfoRequest.TotalPeriodicPensionBenefit = 0;
                    _InfoRequest.PaymentPeriodMonths = 0;
                    _InfoRequest.MonthlyPensionBenefit = 0;
                    _InfoRequest.PeriodicPaymentType = null;
                    _InfoRequest.AnnuityCompany = null;
                    AnnuityBankName = null;
                    AnnuityBankBranch = null;
                    AnnuityAccountNumber = null;

                    _InfoRequest.LumpSumAmount = _InfoRequest.TotalPensionBenefit;
                    CheckPPIP();

                    CheckValidateBerdasarkanTypepensiun(_InfoRequest.LumpSumAmount);
                    break;
                case nameof(PaymentMethodType.Periodic):
                    _InfoRequest.LumpSumPercentage = null;
                    _InfoRequest.LumpSumAmount = 0;
                    _InfoRequest.PeriodicPercentage = 0;
                    _InfoRequest.PeriodicAmountPerMonth = _InfoRequest.TotalPensionBenefit;
                    break;
                default:
                    break;
            }
        }
        else
        {
            switch (type)
            {
                case nameof(PaymentMethodType.LumpSum):
                    _InfoRequest.LumpSumPercentage = 0;
                    _InfoRequest.PeriodicPercentage = null;
                    _InfoRequest.PeriodicAmountPerMonth = 0;
                    _InfoRequest.PeriodicPensionDeduction = 0;
                    _InfoRequest.TotalPeriodicPensionBenefit = 0;
                    _InfoRequest.PaymentPeriodMonths = 0;
                    _InfoRequest.MonthlyPensionBenefit = 0;
                    _InfoRequest.PeriodicPaymentType = null;
                    _InfoRequest.AnnuityCompany = null;
                    AnnuityBankName = null;
                    AnnuityBankBranch = null;
                    AnnuityAccountNumber = null;
                    var totallumpSumAmount = _InfoRequest.RewardFactor == 0 ? _InfoRequest.CurrentFactor * _InfoRequest.LumpSumFactor * _InfoRequest.PhDp * _form.YearsOfService : (_InfoRequest.RewardFactor / 100) * _InfoRequest.CurrentFactor * _InfoRequest.LumpSumFactor * _InfoRequest.PhDp * _form.YearsOfService;
                    _InfoRequest.LumpSumAmount = totallumpSumAmount;
                    _InfoRequest.TotalLumpSumPensionBenefit = totallumpSumAmount;
                    CheckPhdp();

                    CheckValidateBerdasarkanTypepensiun(_InfoRequest.LumpSumAmount);

                    break;
                case nameof(PaymentMethodType.Periodic):
                    _InfoRequest.LumpSumPercentage = null;
                    _InfoRequest.LumpSumAmount = 0;
                    _InfoRequest.PeriodicPercentage = 0;
                    var totalPeriodicAmount = _InfoRequest.RewardFactor == 0 ? _InfoRequest.CurrentFactor * _InfoRequest.PhDp * _form.YearsOfService : (_InfoRequest.RewardFactor / 100) * _InfoRequest.CurrentFactor * _InfoRequest.LumpSumFactor * _InfoRequest.PhDp * _form.YearsOfService;
                    _InfoRequest.PeriodicAmountPerMonth = totalPeriodicAmount;
                    _InfoRequest.TotalPeriodicPensionBenefit = totalPeriodicAmount;
                    getPotonganPensiun();
                    break;
                default:
                    getPotonganPensiun();
                    break;
            }
        }

        _InfoRequest.PaymentMethodType = type;
        StateHasChanged();
    }

    private void CheckValidateBerdasarkanTypepensiun(decimal? total)
    {
        if (total > _DataPdpSetting.MaximumAmountforLumpSum)
        {
            _Snackbar.ShowWarning($"Total Manfaat Pensiun melebihi batas maksimal pada Peraturan Dana Pensiun");

            _InfoRequest.PaymentMethodType = PaymentMethodType.LumpsumAndPeriodic.ToString();
            StateHasChanged();
            return;
        }
    }

    private void CheckPhdp()
    {
        if (_InfoRequest.PhDp > _DataPdpSetting.MaximumAmountforLumpSum)
        {
            _Snackbar.ShowWarning($"Tipe pembayaran seklaigus tidak bisa di gunakan karena PhDP lebih besar dari Batas Maksimum Pembayaran Iuran Manfaat Sekaligus, dimana Batas Maksimum Pembayaran Iuran Manfaat Sekaligus yaitu {_DataPdpSetting.MaximumAmountforLumpSum.ToCurrencyFormat()}");
            _InfoRequest.PaymentMethodType = PaymentMethodType.LumpsumAndPeriodic.ToString();
            StateHasChanged();
        }
    }

    private void CheckPPIP()
    {
        if (_InfoRequest.TotalPensionBenefit > _DataPdpSetting.MaximumAmountforLumpSum)
        {
            _Snackbar.ShowWarning($"Tipe pembayaran seklaigus tidak bisa di gunakan karena Total Manfaat Pensiun lebih besar dari Batas Maksimum Pembayaran Iuran Manfaat Sekaligus , dimana Batas Maksimum Pembayaran Iuran Manfaat Sekaligus yaitu {_DataPdpSetting.MaximumAmountforLumpSum.ToCurrencyFormat()}");
            _InfoRequest.PaymentMethodType = PaymentMethodType.LumpsumAndPeriodic.ToString();
            StateHasChanged();
        }
    }

    private async Task GetBenficaryParticipant()
    {
        _statusPtkpIsLoading = true;
        StateHasChanged();

        try
        {
            var param = new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter =
                [
                    new FilterRequest("coreparticipantid", _LoggedUser.CoreParticipantId.ToString())
                ],
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            var getbeneficary = await _participantService.BeneficiaryList(param);

            if (getbeneficary.Succeeded)
            {
                if (!getbeneficary.List.Any())
                {
                    _Snackbar.ShowWarning($"Untuk Penerima Manfaat tidak di temukan silahkan buat terlebih dahulu data penerima manfaat");
                    return;
                }

                BeneficaryParticipant = getbeneficary.List;
                AllBeneficaryParticipant = getbeneficary.List;
                BeneficiaryRelation = BeneficaryParticipant.Select(p => p.BeneficiaryRelation).ToList();


                if (_form.IdBenefitPayment.HasValue && _form.IdBeneficaryParticipant.HasValue)
                {
                    _BeneficiarySelectedItem = getbeneficary.List.Where(a => a.Id == _form.IdBeneficaryParticipant).FirstOrDefault();
                }
            }
            else
            {
                _Snackbar.ShowError($"Error While Request Beneficary Participant:: {getbeneficary.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error at GetCounterpart :: {ex.Message}");
        }
        _statusPtkpIsLoading = false;
        StateHasChanged();
    }

    private async Task GetBenficaryMemberParticipant()
    {
        Console.WriteLine("Masuk kesini bang", _form.IdParticipant.ToString());
        _statusPtkpIsLoading = true;
        StateHasChanged();

        try
        {
            var param = new ListRequest
            {
                Start = 1,
                Length = 100,
                Filter =
                [
                    new FilterRequest("coregroupparticipantmemberid", _form.IdParticipant.ToString())
                ],
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            var getbeneficary = await _groupParticipantService.MemberBeneficiaryList(param);

            if (getbeneficary.Succeeded)
            {
                if (!getbeneficary.List.Any())
                {
                    _Snackbar.ShowWarning($"Untuk Penerima Manfaat tidak di temukan silahkan buat terlebih dahulu data penerima manfaat");
                    return;
                }

                BeneficaryParticipant = getbeneficary.List.Select(p => new ParticipantBeneficiaryResponse
                {
                    Name = p.Name,
                    PlaceOfBirth = p.PlaceOfBirth,
                    DateOfBirth = p.DateOfBirth,
                    BeneficiaryRelation = p.BeneficiaryRelation,
                    ParticipantId = p.GroupParticipantMemberId,
                    Id = p.Id,
                    IdNumber = p.IdNumber,
                    CreatedAt = p.CreatedAt,
                    CreatedBy = p.CreatedBy,
                    UpdatedAt = p.UpdatedAt,
                    UpdatedBy = p.UpdatedBy
                }).ToList();

                AllBeneficaryParticipant = BeneficaryParticipant;

                BeneficiaryRelation = BeneficaryParticipant.Select(p => p.BeneficiaryRelation).ToList();

                if (_form.IdBenefitPayment.HasValue && _form.IdBeneficaryParticipant.HasValue)
                {
                    _BeneficiarySelectedItem = BeneficaryParticipant.Where(a => a.Id == _form.IdBeneficaryParticipant).FirstOrDefault();
                }
            }
            else
            {
                _Snackbar.ShowError($"Error While Request Memeber Beneficary:: {getbeneficary.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error at GetCounterpart :: {ex.Message}");
        }
        _statusPtkpIsLoading = false;
        StateHasChanged();
    }

    public async Task OnPenerimaManfaatChange(MasterValueReferenceModel? relation)
    {
        if (relation == null)
        {
            BeneficaryParticipant = AllBeneficaryParticipant;
            _InfoRequest.Name = string.Empty;
            _InfoRequest.IdCardNumber = string.Empty;
            _BeneficiarySelectedItem = null;
            _InfoBeneficiaryRelationSelectedItem = null;
        }
        else
        {
            _InfoBeneficiaryRelationSelectedItem = relation;
            _InfoRequest.Relation = relation.Code;
            BeneficaryParticipant = AllBeneficaryParticipant
                .Where(p => p.BeneficiaryRelation.Code == relation.Code)
                .ToList();
        }

        StateHasChanged();
    }

    public async Task OnBeneficaryChange(ParticipantBeneficiaryResponse? benficary)
    {
        if (benficary == null)
        {
            _InfoRequest.Name = string.Empty;
            _InfoRequest.IdCardNumber = string.Empty;
            _BeneficiarySelectedItem = null;
        }
        else
        {
            _InfoRequest.Name = benficary?.Name;
            _InfoRequest.IdCardNumber = benficary?.IdNumber;
            _BeneficiarySelectedItem = benficary;

            if (_InfoBeneficiaryRelationSelectedItem.Code == "4")
            {
                _ = SetPenerimaManfaatSamaDenganPeserta();
            }

        }

        StateHasChanged();
    }

    private IMask MaskNomor()
    {
        return new PatternMask("0000 0000 0000 0000 0000")
        {
            CleanDelimiters = true
        };
    }

    private async Task GetBankInfoMember()
    {
        try
        {
            var res = await _groupParticipantService.MemberDetail(_form.IdParticipantGuid.Value);
            if (res.Succeeded)
            {
                _InfoRequest.BankName = res.Data.BankName;
                _InfoRequest.BankAccountNumber = res.Data.BankAccountNumber;
                _InfoRequest.BankAccountName = res.Data.BankAccountName;

                _DataSameAsParticipant = true;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Set Penerima Manfaat Sama Dengan Peserta :: {res.GetErrorMessage()}");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"terjadi error get bank account memeber  = {ex.Message}");
        }
    }

    private async Task SetPenerimaManfaatSamaDenganPeserta()
    {
        if (!await _DialogService.Confirm())
            return;

        _form.SetLoading(true);
        _FormIsLoading = true;
        StateHasChanged();

        try
        {

            var res = await _BenefitPaymentService.Get(_form.IdBenefitPayment.Value);
            if (res.Succeeded)
            {
                _InfoRequest.Name = res.Data.Name;
                _InfoRequest.Tin = res.Data.Tin;
                _InfoRequest.Email = res.Data.Email;
                _InfoRequest.AddressLine = res.Data.AddressLine;
                _InfoRequest.Rt = res.Data.Rt;
                _InfoRequest.Rw = res.Data.Rw;
                _InfoRequest.ZipCode = res.Data.ZipCode;
                _InfoRequest.Province = res.Data.Province;
                _InfoRequest.Municipal = res.Data.Municipal;
                _InfoRequest.District = res.Data.District;
                _InfoRequest.UrbanVillage = res.Data.UrbanVillage;
                _InfoRequest.MobilePhone = res.Data.MobilePhone;
                //_InfoRequest.IdCardNumber = res.Data.IdCardNumber;


                _DataSameAsParticipant = true;

                if (_LoggedUser.ParticipantType == ParticipantType.Group)
                    _ = GetBankInfoMember();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Set Penerima Manfaat Sama Dengan Peserta :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Set Penerima Manfaat Sama Dengan Peserta :: {ex.Message}");
        }

        _form.SetLoading(false);
        _FormIsLoading = false;
        StateHasChanged();
    }

    private async Task ShowDialogReference()
    {
        List<FilterRequest> filters =
        [
            new FilterRequest("coreparticipantid", _LoggedUser.CoreParticipantId.ToString())
        ];
        var param = new DialogParameters
        {
            { "Filters", filters }
        };

        var dialog = await _DialogService.ShowAsync<DialogBankAccountReference>("Pilih Akun", param, DialogWidth.MD);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            var data = dialogResult.Data as ParticipantBankAccountResponse;

            _ReferenceAkunBankText = $"{data.AccountNumber} - {data.AccountName}";

            _InfoRequest.BankAccountNumber = data.AccountNumber;
            _InfoRequest.BankAccountName = data.AccountName;
            _InfoRequest.BankName = data.BankName;
            _InfoRequest.BankBranchName = data.BankBranchName;

            StateHasChanged();
        }
    }

    // belum ada modal dialog insurance company
    private async Task ShowDialogInsuranceCompanyReference()
    {
        List<FilterRequest> filters =
        [
            //new FilterRequest("coreparticipantid", _LoggedUser.CoreParticipantId.ToString())
        ];
        var param = new DialogParameters
        {
            { "Filters", filters }
        };
        var dialog = await _DialogService.ShowAsync<DialogInsuranceCompaniesReference>("Pilih Perusahaan Anuitas", param, DialogWidth.MD);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            var data = dialogResult.Data as InsuranceCompaniesResponse;

            _ReferenceInsuranceCompanyText = data.CompanyName;

            _InfoRequest.AnnuityCompany = data.CoreInsuranceCompanyId;
            AnnuityAccountNumber = data?.AccountNumber;
            AnnuityBankBranch = data?.BankBranch;
            AnnuityBankName = data?.BankName;

            StateHasChanged();
        }
    }

    public void OnClearAnnuitasCompany()
    {
        _InfoRequest.AnnuityCompany = null;
        AnnuityAccountNumber = string.Empty;
        AnnuityBankBranch = string.Empty;
        AnnuityBankName = string.Empty;
        StateHasChanged();
    }

    private async Task SetRekeningInformasi()
    {
        _form.SetLoading(true);

        try
        {

            var res = await _groupParticipantService.MemberDetail(_form.IdParticipantGuid.Value);
            if (res.Succeeded)
            {
                _InfoRequest.BankAccountNumber = res.Data.BankAccountNumber;
                _InfoRequest.BankAccountName = res.Data.BankAccountName;
                _InfoRequest.BankName = res.Data.BankName;
                _InfoRequest.BankBranchName = string.Empty;

                StateHasChanged();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at SetRekeningInformasi :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at SetRekeningInformasi :: {ex.Message}");
        }

        _form.SetLoading(false);

        _ = GetData();
    }

    public async Task CalculatedAccumulatedContribution(DateOnly? transactionDate)
    {
        _AccumulatedIsLoading = true;
        StateHasChanged();

        try
        {
            var param = new GetAccumulatedContributionsRequest
            {
                CoreParticipantId = _form.IdParticipant,
                ParticipantType = _LoggedUser.ParticipantType,
                TransactionDate = transactionDate.Value,
                CoreProductId = _LoggedUser.CoreProductId,
                BeneficaryType = _form.CodePensionBenefitType,

            };
            var calculated = await _BenefitPaymentBeneficiaryService.AccumulatedContributions(param);

            if (calculated.Succeeded)
            {
                _InfoRequest.ParticipantContribution = Math.Round(calculated.Data.ParticipantContribution.Value, 2);
                _InfoRequest.EmployerContribution = Math.Round(calculated.Data.EmployerContribution.Value, 2);
                _InfoRequest.VoluntaryContribution = Math.Round(calculated.Data.VoluntaryContribution.Value, 2);
                _InfoRequest.InvestmentReturn = Math.Round(calculated.Data.InvestmentReturn.Value, 2);
                _InfoRequest.PensionBenefit = calculated.Data.PensionBenefit.Value;

                if (_InfoRequest.PensionBenefitDeduction > 0)
                {
                    OnBlurPensiounDeduction();
                }
                else
                {
                    _InfoRequest.TotalPensionBenefit = _InfoRequest.PensionBenefit;
                }

            }
            else
            {
                _Snackbar.ShowError($"Error While Request  Calculation Contribution:: {calculated.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error at Calculated Accumulated Contribution :: {ex.Message}");
        }

        _AccumulatedIsLoading = false;
        StateHasChanged();
    }

    public void OnBlurPensiounDeduction()
    {
        //if (_InfoRequest.PensionBenefitDeduction > _PotonganPensiun)
        //{
        //    _Snackbar.ShowWarning($"Total Manfaat Pensiun melebihi batas maksimal pada Peraturan Dana Pensiun untuk jenis manfaat pensiun ini");
        //    return;
        //}

        _InfoRequest.TotalPensionBenefit = _InfoRequest.PensionBenefit - ((_InfoRequest.PensionBenefit * _InfoRequest.PensionBenefitDeduction) / 100);
        CheckPPIP();

        StateHasChanged();
    }

    private async Task GetData()
    {
        _form.SetLoading(true);

        try
        {
            var res = await _BenefitPaymentBeneficiaryService.Get(_form.IdBenefitPayment.Value);
            if (res.Succeeded)
            {
                var obj = res.Data;
                if (obj != null)
                {
                    _InfoRequest = _Mapper.Map<BenefitPaymentBeneficiaryRequest>(obj);
                    _form.IdBenefitPaymentBeneficiary = obj.Id;
                    _InfoRequest.AnnuityCompany = obj.InsuranceCompany?.CoreInsuranceCompanyId;
                    _InfoRequest.CoreParticipantBeneficiaryId = obj.CoreParticipantBeneficiaryId;
                    _InfoRequest.BenefitPaymentId = obj.BenefitPaymentId;
                    AnnuityAccountNumber = obj.InsuranceCompany?.AccountNumber;
                    AnnuityBankBranch = obj.InsuranceCompany?.BankBranch;
                    AnnuityBankName = obj.InsuranceCompany?.BankName;
                    _ReferenceAkunBankText = $"{obj.BankAccountNumber} - {obj.BankAccountName}";
                    _DataSameAsParticipant = obj.Relation == "Diri Sendiri";


                    //_InfoRequest.CurrentFactor = _DataPdpSetting?.CurrentFactorPercentage;

                    if (obj.CoreParticipantBeneficiaryId.HasValue)
                    {
                        _BeneficiarySelectedItem = BeneficaryParticipant.Where(a => a.CoreParticipantBeneficiaryId == obj.CoreParticipantBeneficiaryId).FirstOrDefault();
                    }

                    if (obj.PtkpstatusId.HasValue)
                    {
                        _PtkpStatusSelectedItem = _listPtkpStatus.Where(a => a.CorePtkpstatusSettingId == obj.PtkpstatusId).FirstOrDefault();
                    }

                    _InfoBeneficiaryRelationSelectedItem = obj.BeneficiaryRelation;

                    _ReferenceInsuranceCompanyText = obj.InsuranceCompany?.CompanyName;
                }
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData :: {ex.Message}");
        }

        _form.SetLoading(false);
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
        _FormIsLoading = true;
        StateHasChanged();

        try
        {
            _InfoRequest.BenefitPaymentId = _form.IdBenefitPayment.Value;
            //_InfoRequest.ParticipantDocumentNo = _form.ParticipantDocumentNo;
            _InfoRequest.ParticipantType = _LoggedUser.ParticipantType;
            _InfoRequest.CoreParticipantBeneficiaryId = _BeneficiarySelectedItem.CoreParticipantBeneficiaryId;
            _InfoRequest.PtkpstatusId = _PtkpStatusSelectedItem?.CorePtkpstatusSettingId;
            _InfoRequest.Relation = _InfoBeneficiaryRelationSelectedItem.Value;
            _InfoRequest.BeneficiaryRelationCode = _InfoBeneficiaryRelationSelectedItem.Code;

            if (!_form.IdBenefitPaymentBeneficiary.HasValue)
            {
                var save = await _BenefitPaymentBeneficiaryService.Add(_InfoRequest);
                if (!save.Succeeded) {
                    result.Error("Failed save data benefit payment beneficiary", save.Message);
                    return result;
                }

                result.OK();
                _form.IdBenefitPaymentBeneficiary = save.Data;
            }
            else
                result = await _BenefitPaymentBeneficiaryService.Edit(_form.IdBenefitPaymentBeneficiary.Value, _InfoRequest);

            if (result != null && result.Succeeded)
            {
                _Snackbar.ShowSuccess($"{(_form.IdBenefitPaymentBeneficiary.HasValue ? "Tambah" : "Ubah")} Berhasil.");
                
            }
            else if (result != null && !result.Succeeded)
                _Snackbar.ShowError($"Something went wrong while request :: {result.GetErrorMessage()}");
            else if (result == null)
                _Snackbar.ShowError("Something Went Wrong! Response is Null!");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Save :: {ex.Message}");
        }

        _form.SetLoading(false);
        _FormIsLoading = false;
        StateHasChanged();

        return result;
    }

    private async Task<GridData<TableRowWrapper<FundPositionResponse>>> GetDataTableFundPosition(GridState<TableRowWrapper<FundPositionResponse>> state)
    {
        var result = new GridData<TableRowWrapper<FundPositionResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        if (_form.IdParticipant == 0)
        {
            _FundPositionDate = null;
            StateHasChanged();

            return result;
        }

        _TableFundPositionIsLoading = true;
        StateHasChanged();

        try
        {
            var param = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new FilterRequest("additional_filter", "by_max_date_value"),
                    new FilterRequest("additional_filter_by_max_date_value", $"{_form.TransactionDate:yyyy-MM-dd}"),
                    new FilterRequest("participantid", $"{_form.IdParticipant}"),
                    new FilterRequest("participanttype", _LoggedUser.ParticipantType.ToString()),
                    new FilterRequest("productid", $"{_LoggedUser.CoreProductId}"),
                    new FilterRequest("status", StatusApproval.Approved.ToString())
                ],
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            if (state.SortDefinitions.Count > 0)
            {
                var obj = state.SortDefinitions.FirstOrDefault();
                param.Sort = new SortRequest(obj.SortBy.Replace("Data.", ""), obj.Descending ? SortTypeEnum.DESC : SortTypeEnum.ASC);
            }

            var res = await _FundPositionService.List(param);
            if (res.Succeeded)
            {
                _FundPositionDate = res.List.Select(_ => _.Date).FirstOrDefault();

                result.Items = res.List.GenerateRowNumber(StaticMethod.GetStartRowNumber(param.Start.Value, param.Length.Value)).ToList();
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTable :: {ex.Message}");
        }

        _TableFundPositionIsLoading = false;
        StateHasChanged();

        return result;
    }

    private async Task RegionClear(int i, int type)
    {
        if (i <= 1)
        {
            switch (type)
            {
                case 2: await _AddressKantorCityElement.Clear(); break;
            }
        }

        if (i <= 2)
        {
            switch (type)
            {
                case 2: await _AddressKantorDistrictElement.Clear(); break;
            }
        }

        if (i <= 3)
        {
            switch (type)
            {
                case 2: await _AddressKantorVillageElement.Clear(); break;
            }
        }
    }

    //private void BankValueChanged(BankResponse value)
    //{
    //    _bankSelectedItem = value;
    //    StateHasChanged();
    //}
    #endregion
}
