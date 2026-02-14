namespace Radsoft.DPLK.Front.App.Client.Layout.Shared.Dialog;

public partial class DialogFundReference : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {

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
    private IFundService _FundService { get; set; }

    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    [Parameter]
    public List<FilterRequest> Filters { get; set; } = [];
    #endregion

    #region Field
    private string _FilterSearch = string.Empty;
    private bool _TableIsLoading = false;
    private MudDataGrid<TableRowWrapper<FundResponse>> _Table;
    #endregion

    #region Method

    private async Task<GridData<TableRowWrapper<FundResponse>>> GetDataTable(GridState<TableRowWrapper<FundResponse>> state)
    {
        var result = new GridData<TableRowWrapper<FundResponse>>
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
                    new("status", StatusApproval.Approved.ToString())
                ],
                Sort = state.SortDefinitions.GetColumnSort("createdat", SortTypeEnum.DESC, new Dictionary<string, string>
                {
                    { "Currency.Nama", "mvcurrency" },
                    { "RiskAppetite.Nama", "mvriskappetite" }
                })
            };

            if (Filters.Count > 0)
                param.Filter.AddRange(Filters);

            if (!string.IsNullOrEmpty(_FilterSearch))
                param.Filter.Add(new("name", _FilterSearch));

            var res = await _FundService.List(param);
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

    private async Task PilihData(FundResponse data)
    {
        if (!await _DialogService.Confirm())
            return;

        _MudDialog.Close(DialogResult.Ok(data));
    }
    #endregion
}
