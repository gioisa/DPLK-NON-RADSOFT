namespace Radsoft.DPLK.Front.App.Client.Pages.InvestmentTransfer;

public partial class Index : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            SetName();
            StateHasChanged();
        }
        else if (_LoggedUser != null && _Table != null && !_HasReloadedAfterLogin)
        {
            _Table.ReloadServerData();
            _HasReloadedAfterLogin = true;
        }
        
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private NavigationManager Nav { get; set; }
    [Inject]
    private IInvestmentTransferService _InvestmentTransferService { get; set; }

    #endregion

    #region Element
    private MudDataGrid<TableRowWrapper<InvestmentTransferResponse>> _Table;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;
    private string _ActiveTabName = "";

    private bool _IsMemberMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic;
    private bool _IsCompanyMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic;
    private bool _IsIndividuMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Individu;

    private string _FilterSearchDocument = string.Empty;
    private DateTime? _FilterDate = null;
    private FilterSelect _FilterStatusSelected = null;
    private bool _TableIsLoading = false;
    private int _TotalData = 0;
    private bool _HasReloadedAfterLogin = false;

    private List<FilterSelect> _FilterStatusItems = new()
    {
        new FilterSelect("", "Semua"),
        new FilterSelect(StatusApproval.Draft.ToString(), "Draft"),
        new FilterSelect(StatusApproval.Pending.ToString(), "Pending"),
        new FilterSelect(StatusApproval.Approved.ToString(), "Approved"),
        new FilterSelect(StatusApproval.Rejected.ToString(), "Reject")
    };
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

    private void NavigateToAddInvestmentTransfer()
    {
        Nav.NavigateTo("/InvestmentTransfer/Add");
    }

    private void NavigateToDetail(TableRowWrapper<InvestmentTransferResponse> item)
    {
        Nav.NavigateTo($"/InvestmentTransfer/Detail/{item.Data.DocumentNo}");
    }

    private void OnFilterDateChanged(DateTime? date)
    {
        _FilterDate = date;
        _Table?.ReloadServerData();
    }

    private void OnFilterStatusChanged()
    {
        _Table?.ReloadServerData();
    }

    private async Task<GridData<TableRowWrapper<InvestmentTransferResponse>>> GetDataTable(GridState<TableRowWrapper<InvestmentTransferResponse>> state)
    {
        var result = new GridData<TableRowWrapper<InvestmentTransferResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        if (_LoggedUser is null)
            return result;

        _TableIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new("coreparticipantid", $"{_LoggedUser.CoreParticipantId}")
                ],
                Sort = state.SortDefinitions.GetColumnSort("createdat", SortTypeEnum.DESC)
            };

            if (!string.IsNullOrEmpty(_FilterSearchDocument))
                req.Filter.Add(new("documentno", _FilterSearchDocument));

            if (_FilterDate.HasValue)
                req.Filter.Add(new("formdate", _FilterDate.Value.ToString("yyyy-MM-dd")));

            if (_FilterStatusSelected is not null && !string.IsNullOrEmpty(_FilterStatusSelected.Key))
                req.Filter.Add(new("status", _FilterStatusSelected.Key));

            var res = await _InvestmentTransferService.List(req);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
                _TotalData = res.Count ?? 0;
            }
        }
        catch (Exception ex)
        {
        }
        finally
        {
            _TableIsLoading = false;
            StateHasChanged();
        }

        return result;
    }
    #endregion
}
