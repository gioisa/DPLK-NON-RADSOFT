namespace Radsoft.DPLK.Front.App.Client.Layout.Shared.Dialog;

public partial class DialogFundPositionReference : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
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
    private IFundPositionService _FundPositionService { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }

    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    [Parameter]
    public List<FilterRequest> Filters { get; set; } = [];
    [Parameter]
    public long? CoreParticipantId { get; set; }
    [Parameter]
    public ParticipantType? ParticipantTypeParam { get; set; }
    [Parameter]
    public long? CoreProductId { get; set; }
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;
    private bool _IsMemberMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic;
    private bool _IsCompanyMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic;
    private bool _IsIndividuMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Individu;

    private string _FilterSearch = string.Empty;
    private bool _TableIsLoading = false;
    private MudDataGrid<TableRowWrapper<FundPositionResponse>> _Table;
    #endregion

    #region Method

    private async Task<GridData<TableRowWrapper<FundPositionResponse>>> GetDataTable(GridState<TableRowWrapper<FundPositionResponse>> state)
    {
        var result = new GridData<TableRowWrapper<FundPositionResponse>>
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
                Filter = [
                    new("additional_filter", "by_max_date"),
                    new("status", StatusApproval.Approved.ToString())
                ],
                Sort = state.SortDefinitions.GetColumnSort("createdat", SortTypeEnum.DESC, new Dictionary<string, string>())
            };

            if (CoreParticipantId.HasValue)
                param.Filter.Add(new("coreparticipantid", $"{CoreParticipantId.Value}"));

            if (ParticipantTypeParam.HasValue)
                param.Filter.Add(new("participanttype", $"{ParticipantTypeParam.Value}"));

            if (CoreProductId.HasValue)
                param.Filter.Add(new("coreproductid", $"{CoreProductId.Value}"));

            if (Filters.Count > 0)
                param.Filter.AddRange(Filters);

            if (!string.IsNullOrEmpty(_FilterSearch))
                param.Filter.Add(new("fundname", _FilterSearch));

            var res = await _FundPositionService.List(param);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(param.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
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

    private async Task PilihData(FundPositionResponse data)
    {
        if (!await _DialogService.Confirm())
            return;

        _MudDialog.Close(DialogResult.Ok(data));
    }
    #endregion
}

