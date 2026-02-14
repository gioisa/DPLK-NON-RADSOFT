namespace Radsoft.DPLK.Front.App.Client.Pages.Iuran.Tab.ContributionRequest;

public partial class DialogDetail : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await GetData();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private IGroupContributionService _GroupContributionService { get; set; }
    [Inject]
    private IGroupContributionMemberService _GroupContributionMemberService { get; set; }
    [Inject]
    private ICashRefService _CashRefService { get; set; }
    [Parameter]
    public Guid GroupContributionId { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<TableRowWrapper<GroupContributionMemberResponse>> _TableMember;
    #endregion

    #region Field
    private bool _DialogIsLoading;
    private GroupContributionResponse _Data = null;
    private CashRefResponse _CashRefSelectedItem = null;
    #endregion

    #region Method
    private async Task GetData()
    {
        _DialogIsLoading = true;
        StateHasChanged();

        try
        {
            var res = await _GroupContributionService.Get(GroupContributionId);
            if (res.Succeeded)
            {
                _Data = res.Data;
                await GetCashRef();
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetData :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetData :: {ex.Message}");
        }

        _DialogIsLoading = false;
        StateHasChanged();
    }

    private async Task<GridData<TableRowWrapper<GroupContributionMemberResponse>>> GetDataTableMember(GridState<TableRowWrapper<GroupContributionMemberResponse>> state)
    {
        var result = new GridData<TableRowWrapper<GroupContributionMemberResponse>>
        {
            Items = [],
            TotalItems = 0
        };

        if (GroupContributionId == Guid.Empty)
            return result;

        try
        {
            var req = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.Page,
                Filter =
                [
                    new("groupcontributionid", GroupContributionId.ToString())
                ],
                Sort = state.SortDefinitions.GetColumnSort("createdat", SortTypeEnum.ASC)
            };
            var res = await _GroupContributionMemberService.List(req);
            if (res.Succeeded)
            {
                result.Items = [.. res.List.GenerateRowNumber(req.GetStartRowNumber())];
                result.TotalItems = res.Count ?? 0;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetDataTableMember :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetDataTableMember :: {ex.Message}");
        }

        return result;
    }

    private async Task GetCashRef()
    {
        try
        {
            var res = await _CashRefService.Get(_Data.CoreCashRefId ?? 0);
            if (res.Succeeded)
            {
                _CashRefSelectedItem = res.Data;
            }
            else
                _Snackbar.ShowError($"Something went while request at GetCashRef :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetCashRef :: {ex.Message}");
        }
    }
    #endregion
}
