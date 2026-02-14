
namespace Radsoft.DPLK.Front.App.Client.Pages.PengajuanPensiun;

public partial class Index : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();

            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
            {
                _participantId = _LoggedUser.CoreParticipantId;
            }
            else { 
                _participantId = _LoggedUser.CoreGroupParticipantMemberId;
            }

            var countBenefitPayment = await CountBenefitPayment(_participantId);

            if (countBenefitPayment.Data > 0)
            {
                _showListBenefitPayment = true;
                //await _TableBenefitPayment.ReloadServerData();
            }

                

            StateHasChanged();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    NavigationManager Nav { get; set; }
    [Inject]
    IBenefitPaymentService _BenefitPaymentService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<BenefitPaymentResponse>> _TableBenefitPayment;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;

    bool _TableIsLoading = false;
    long _participantId = 0;
    string _FilterSearch;
    int _TotalData = 0;

    bool _showListBenefitPayment = false;

    private FilterSelect _FilterStatusSelected = new FilterSelect("register", "Semua");
    #endregion

    #region Additional Data
    private List<FilterSelect> _FilterStatusItems =
    [
        new FilterSelect("register", "Semua"),
            new FilterSelect(StatusApproval.Draft.ToString(), StatusApproval.Draft.ToString()),
            new FilterSelect(StatusApproval.ProcessApproval.ToString(), "Dalam Proses Approval"),
            new FilterSelect(StatusApproval.Rejected.ToString(), StatusApproval.Rejected.ToString())

    ];
    #endregion

    #region Method
    private string SectionTitle()
    {
        string result = "- ";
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

    #region Count Data Benefit Payment
    private async Task<ObjectResponse<int>> CountBenefitPayment(long participantId) {
        var result = new ObjectResponse<int>();
        try
        {
            var res = await _BenefitPaymentService.Count(participantId);
            return res;
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTable :: {ex.Message}");
        }

        return result;
    }
    #endregion

    private async Task<GridData<TableRowWrapper<BenefitPaymentResponse>>> ListBenefitPayment(GridState<TableRowWrapper<BenefitPaymentResponse>> state)
    {
        var result = new GridData<TableRowWrapper<BenefitPaymentResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        _TableIsLoading = true;
        StateHasChanged();

        try
        {

            var param = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new FilterRequest("coreparticipantid", _participantId.ToString()),
                ],
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            if (!string.IsNullOrEmpty(_FilterSearch))
                param.Filter.Add(new FilterRequest("search", _FilterSearch));

            var res = await _BenefitPaymentService.List(param);
            if (res.Succeeded)
            {
                result.Items = res.List.GenerateRowNumber(StaticMethod.GetStartRowNumber(param.Start.Value, param.Length.Value)).ToList();
                result.TotalItems = res.Count ?? 0;
                _TotalData = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTable :: {ex.Message}");
        }

        _TableIsLoading = false;
        StateHasChanged();

        return result;
    }

    private void FilterSearchKeyPress(KeyboardEventArgs args)
    {
        if (args != null && args.Key != null)
        {
            _TableBenefitPayment.ReloadServerData();
        }
    }

    private void NavigateToFormPengajuan()
    {
        Nav.NavigateTo("/PengajuanPensiun/Form");
    }
    #endregion
}
