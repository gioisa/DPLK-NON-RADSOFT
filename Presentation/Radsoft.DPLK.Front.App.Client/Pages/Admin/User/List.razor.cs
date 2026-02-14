namespace Radsoft.DPLK.Front.App.Client.Pages.Admin.User;

public partial class List : ComponentBase
{
    #region Override

    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IUserService _UserService { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<UserAccountResponse>> _Table;
    #endregion

    #region Field
    private bool _TableIsLoading;
    private string _FilterSearch = string.Empty;

    private FilterSelect _FilterUserRoleSelectedItem = new("All", null);

    #endregion

    #region Additional Data
    private List<FilterSelect> _FilterUserRoles =
    [
        new("All", null),
        new(UserRole.Administrator.ToString(), $"{(int)UserRole.Administrator}"),
        new(UserRole.Participant.ToString(), $"{(int)UserRole.Participant}"),
        new(UserRole.Candidate.ToString(), $"{(int)UserRole.Candidate}")
    ];
    #endregion

    #region Method
    private void FilterSearchKeyPress(KeyboardEventArgs args)
    {
        if (args != null && args.Key != null && _FilterSearch.Length > 2)
            _Table.ReloadServerData();
    }

    private async Task<GridData<TableRowWrapper<UserAccountResponse>>> GetDataTable(GridState<TableRowWrapper<UserAccountResponse>> state)
    {
        var result = new GridData<TableRowWrapper<UserAccountResponse>>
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
                Filter = [],
                Sort = new SortRequest("CreatedAt", SortTypeEnum.DESC)
            };

            if (state.SortDefinitions.Count > 0)
            {
                var obj = state.SortDefinitions.FirstOrDefault();
                param.Sort = new SortRequest(obj.SortBy.Replace("Data.", ""), obj.Descending ? SortTypeEnum.DESC : SortTypeEnum.ASC);
            }

            if (_FilterUserRoleSelectedItem != null)
                param.Filter.Add(new FilterRequest("role", _FilterUserRoleSelectedItem.Value));

            if (!string.IsNullOrEmpty(_FilterSearch))
                param.Filter.Add(new FilterRequest("email", _FilterSearch));

            var res = await _UserService.List(param);
            if (res.Succeeded)
            {
                result.Items = res.List.GenerateRowNumber(param.GetStartRowNumber()).ToList();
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
    #endregion
}
