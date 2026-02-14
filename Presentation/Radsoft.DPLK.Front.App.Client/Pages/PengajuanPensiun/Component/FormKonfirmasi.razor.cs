using Radsoft.DPLK.Front.App.Client.Services.PengajuanPensiun;
using System.Globalization;

namespace Radsoft.DPLK.Front.App.Client.Pages.PengajuanPensiun.Component;

public partial class FormKonfirmasi : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();

            _ = GetPtkpStatus();

            _ = GetInformasiPendaftaran();

            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
            {
                SetDataParticipant(_LoggedUser.ParticipantId);
            }

            _ = GetDataPembayaranManfaat();

            _ = GetReferenceFile();

            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private NavigationManager _NavManager { get; set; }
    [Inject]
    private IMapper _Mapper { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IBenefitPaymentService _BenefitPaymentService { get; set; }
    [Inject]
    private IBenefitPaymentBeneficiaryService _BenefitPaymentBeneficiaryService {  get; set; }
    [Inject]
    private IParticipantService _ParticipantService {  get; set; }
    [Inject]
    private ITaxSettingService _TaxSettingService { get; set; }
    [Inject]
    private IGroupParticipantService _groupParticipantService {  get; set; }
    [Inject]
    private IDocumentPaymentService _DocumentPaymentService { get; set; }
    [Inject]
    private IRepositoryService _RepositoryService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IJSRuntime _Js { get; set; }
    [CascadingParameter]
    private Form _form {  get; set; }
    #endregion

    #region Field Element
    private MudForm _Form;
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
    private string _JenisManfaatPensiun = null;
    private string _MaritalStatus = null;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = new();
    public CultureInfo _Culture_id = CultureInfo.GetCultureInfo("id-ID");
    private MasterValueReferenceModel _PensionBenefitTypeSelectedItem = null;
    private BenefitPaymentResponse _informasiPendaftaran = new();
    private BenefitPaymentBeneficiaryResponse _DataPembayaranManfaat = new();

    private List<PtkpstatusSettingResponse> _listPtkpStatus = new();
    private PtkpstatusSettingResponse? _PtkpStatusSelectedItem = null;

    private List<FileModel> _Files = [];
    #endregion

    #region Method

    private async Task GetInformasiPendaftaran()
    {
        _form.SetLoading(true);

        try
        {
            var res = await _BenefitPaymentService.Get(_form.IdBenefitPayment.Value);
            if (res.Succeeded)
            {
                _informasiPendaftaran = _Mapper.Map<BenefitPaymentResponse>(res.Data);
                _PensionBenefitTypeSelectedItem = _informasiPendaftaran.PensionBenefitType;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetData Informasi Pendaftaran :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData Informasi Pendaftaran:: {ex.Message}");
        }

        _form.SetLoading(false);
    }

    private async void SetDataParticipant(Guid participantId)
    {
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
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at informasi pribadi get :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at informasi pribadu get :: {ex.Message}");
        }
        finally
        {
            _form.SetLoading(false);
        }
    }

    private async Task GetDataPembayaranManfaat()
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
                    _DataPembayaranManfaat = _Mapper.Map<BenefitPaymentBeneficiaryResponse>(obj);
                    _DataPembayaranManfaat.AnnuityCompany = obj.InsuranceCompany?.CoreInsuranceCompanyId;
                    _DataPembayaranManfaat.CoreParticipantBeneficiaryId = obj.CoreParticipantBeneficiaryId;
                    _DataPembayaranManfaat.BenefitPaymentId = obj.BenefitPaymentId;
                    _DataPembayaranManfaat.InsuranceCompany = obj.InsuranceCompany;
                    //_ReferenceAkunBankText = $"{obj.BankAccountNumber} - {obj.BankAccountName}";
                    //_DataSameAsParticipant = obj.Relation == "Diri Sendiri";


                    //_InfoRequest.CurrentFactor = _DataPdpSetting?.CurrentFactorPercentage;

                    //if (obj.CoreParticipantBeneficiaryId.HasValue)
                    //{
                    //    _BeneficiarySelectedItem = BeneficaryParticipant.Where(a => a.CoreParticipantBeneficiaryId == obj.CoreParticipantBeneficiaryId).FirstOrDefault();
                    //}

                    if (obj.PtkpstatusId.HasValue)
                    {
                        _PtkpStatusSelectedItem = _listPtkpStatus.Where(a => a.CorePtkpstatusSettingId == obj.PtkpstatusId).FirstOrDefault();
                    }

                    //_InfoBeneficiaryRelationSelectedItem = obj.BeneficiaryRelation;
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

    private async Task GetPtkpStatus()
    {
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

            var getPtkp = await _TaxSettingService.PtkpStatusSettingList(param);

            if (getPtkp.Succeeded)
            {
                _listPtkpStatus = getPtkp.List;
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
        StateHasChanged();
    }

    private static int RangeTime(DateTime date)
    {
        var today = DateTime.Today;
        int umur = today.Year - date.Year;

        if (date.Date > today.AddYears(-umur))
            umur--;

        return umur;
    }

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
                _Files = res.List.Select(a => new FileModel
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

                _form.FIleBeneficaryList = _Files;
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
                    var obj = _Files.Where(a => a.Kode == item.Modul).FirstOrDefault();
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

    #endregion
}
