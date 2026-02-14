namespace Radsoft.DPLK.Front.App.Client.Layout.Shared.Dialog;

public partial class DialogCashReference : ComponentBase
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
    private ICashRefService _CashRefService { get; set; }
    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<CashRefResponse>> _Table;
    #endregion

    #region Field
    private bool _TableIsLoading = false;
    private string _FilterSearch = string.Empty;
    #endregion

    #region Method
    private async Task<GridData<TableRowWrapper<CashRefResponse>>> GetDataTable(GridState<TableRowWrapper<CashRefResponse>> state)
    {
        var result = new GridData<TableRowWrapper<CashRefResponse>>
        {
            Items = [],
            TotalItems = 0
        };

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
                    new("status", StatusApproval.Active.ToString())
                ],
                Sort = state.SortDefinitions.GetColumnSort("name", SortTypeEnum.ASC)
            };

            if (!string.IsNullOrEmpty(_FilterSearch))
                req.Filter.Add(new("search", _FilterSearch));

            var res = await _CashRefService.List(req);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetDataTable :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTable :: {ex.Message}");
        }

        _TableIsLoading = false;
        StateHasChanged();

        return result;
    }

    private async Task PilihData(CashRefResponse data)
    {
        if (!await _DialogService.Confirm())
            return;

        _MudDialog.Close(DialogResult.Ok(data));
    }
    #endregion
}
