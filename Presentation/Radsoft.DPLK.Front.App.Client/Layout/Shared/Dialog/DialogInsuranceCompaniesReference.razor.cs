namespace Radsoft.DPLK.Front.App.Client.Layout.Shared.Dialog;

public partial class DialogInsuranceCompaniesReference : ComponentBase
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
    private IDialogService _DialogService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IInsuranceCompaniesService _InsuranceCompaniesService { get; set; }
    [CascadingParameter]
    private IMudDialogInstance _MudDialog { get; set; }
    [Parameter]
    public List<FilterRequest> Filters { get; set; } = [];
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<InsuranceCompaniesResponse>> _Table;
    #endregion

    #region Field
    private string _FilterSearch = string.Empty;
    private bool _TableIsLoading = false;
    #endregion

    #region Method
    private async Task<GridData<TableRowWrapper<InsuranceCompaniesResponse>>> GetDataTable(GridState<TableRowWrapper<InsuranceCompaniesResponse>> state)
    {
        var result = new GridData<TableRowWrapper<InsuranceCompaniesResponse>>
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
                    //new FilterRequest("participantid" , Id.ToString()),
                      //new FilterRequest("status", StatusApproval.Approved.ToString())
                ],
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            if (Filters.Count > 0)
                param.Filter.AddRange(Filters);

            if (!string.IsNullOrEmpty(_FilterSearch))
                param.Filter.Add(new("search", _FilterSearch));

            var res = await _InsuranceCompaniesService.List(param);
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

    private async Task PilihData(InsuranceCompaniesResponse data)
    {
        if (!await _DialogService.Confirm())
            return;

        _MudDialog.Close(DialogResult.Ok(data));
    }
    #endregion
}
