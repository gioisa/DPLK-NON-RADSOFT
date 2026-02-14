
using Radsoft.DPLK.Front.App.Client.Pages.PengajuanPensiun.Component;
using Radsoft.DPLK.Front.App.Client.Services.PengajuanPensiun;

namespace Radsoft.DPLK.Front.App.Client.Pages.PengajuanPensiun;

public partial class Form : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }

    protected override void OnParametersSet()
    {
        if (Guid.TryParse(BenefitPaymentId, out var g))
            IdBenefitPayment = g;
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private NavigationManager _NavManager { get; set; }
    [Inject]
    private IBenefitPaymentService _BenefitPaymentService { get; set; }
    [Inject]
    private IRepositoryService _RepositoryService { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    #endregion

    #region Field Public
    public long IdParticipant { get; set; } = 0;
    public Guid? IdParticipantGuid { get; set; }
    public Guid? IdBenefitPayment { get; set; } = null;
    public Guid? IdBenefitPaymentBeneficiary { get; set; }
    public string ParticipantDocumentNo { get; set; } = string.Empty;
    public ProductResponse Product { get; set; }
    public string CodePensionBenefitType { get; set; } = string.Empty;
    public string CodeActuarialParticipantType { get; set; } = string.Empty;
    public Guid? IdBeneficaryParticipant { get; set; }
    public DateTime? TransactionDate { get; set; }
    public DateTime? OldTransactionDate { get; set; }
    public long? OrganizationId { get; set; }
    public Guid? GradeId { get; set; }
    public Guid? PositionId { get; set; }
    public string GradeCode { get; set; }
    public string PositionCode { get; set; }
    public DateOnly? EffectiveWorkingDate { get; set; }
    public DateOnly RetirementDecreeDate { get; set; }
    public int YearsOfService { get; set; }
    public DateTime DateOfBirth { get; set; }
    public List<FileModel> FIleBeneficaryList { get; set; } = new List<FileModel>();
    #endregion

    #region Field Element
    private FormInformasi _FormInformasi;
    private FormPenerimaPembayaranManfaat _FormPenerimaPembayaranManfaat;
    private FormUploadDokumen _FormUploadDokumen;
    private FormKonfirmasi _FormKonfirmasi;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;
    private int _ActiveTabIndex;
    private bool _IsLoading = false;

    [Parameter]
    public string BenefitPaymentId { get; set; }
    #endregion

    #region Method
    public void SetLoading(bool value)
    {
        _IsLoading = value;
        StateHasChanged();
    }

    private void Back()
    {
        if (_ActiveTabIndex == 0)
        {
            _NavManager.NavigateTo("/PengajuanPensiun");
        }
        else
        {
            _ActiveTabIndex--;
            StateHasChanged();
        }
    }

    private string SectionTitle()
    {
        string result = " ";
        if (_LoggedUser == null)
            return result;

        if (_LoggedUser.ParticipantType == ParticipantType.Individu)
            return (result + "Individu");

        if (_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
            return (result + "Instansi");

        if (_LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic)
            return (result + "Member");

        return result;
    }

    private async Task Save()
    {
        var result = new StatusResponse();

        switch (_ActiveTabIndex)
        {
            case 0:
                result = await _FormInformasi.Save();
                break;

            case 1:
                result = await _FormPenerimaPembayaranManfaat.Save();
                break;

            case 2:
                result = await _FormUploadDokumen.Save();
                break;

            case 3:
                await Submit();
                break;
        }

        if (result.Succeeded)
        {
            _ActiveTabIndex++;
            StateHasChanged();
        }
    }

    private async Task Submit()
    {
        if (!await _DialogService.Confirm())
            return;

        if (await CheckFileIsready())
        {
            _Snackbar.ShowWarning("Ada Beberapa Dokument Pendukung Yang Belum Terisi!");
            return;
        }

        SetLoading(true);

        try
        {

            var res = await _BenefitPaymentService.Submit(new SubmitPaymentRequest
            {
                IdBenefitPayment = IdBenefitPayment.Value,
            });

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Process Berhasil");
                _NavManager.NavigateTo("/PengajuanPensiun");
            }
            else if (!res.Succeeded && res.Code == 406)
            {
                var messages = JsonSerializer.Deserialize<List<string>>(res.Message);
                messages = messages.Select(_ => $"<li>{_}</li>").ToList();
                _ = _DialogService.ShowError(message: $"<ul style=\"margin-left: 14px; line-height: 2;list-style: disc !important;\">{(string.Join("", messages))}</ul>");
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at Submit :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Submit :: {ex.Message}");
        }

        SetLoading(false);
    }
    private async Task<bool> CheckFileIsready()
    {
        var moduls = FIleBeneficaryList.Select(a => a.Kode).Distinct().ToList();
        if (FIleBeneficaryList.Any())
        {
            var param = new ListRequest
            {
                Start = 0,
                Length = 0,
                Filter =
                       [
                           new FilterRequest("code", IdBenefitPayment.ToString()),
                            new FilterRequest("moduls", JsonSerializer.Serialize(moduls))
                       ],
                Sort = new SortRequest("id", SortTypeEnum.ASC)
            };

            var uploaded = await _RepositoryService.List(param);

            if (uploaded.Succeeded)
            {
                var dict = uploaded.List;

                foreach (var item in FIleBeneficaryList)
                {
                    if (dict.Any(p => p.Modul == item.Kode))
                    {
                        item.IsUploaded = true;
                    }
                    else
                    {
                        item.IsUploaded = false;
                    }
                }
            }

            bool hasMissingMandatoryFiles =
                     FIleBeneficaryList.Any(x => x.IsMandatory && !x.IsUploaded);

            return hasMissingMandatoryFiles;
        }
        else
            return false;

    }
    #endregion
}
