namespace Radsoft.DPLK.Front.App.Client.Pages.MappingFund.Component;

#region Object
public class FundItemList
{
    public int No { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Currency { get; set; }
    public string Risk { get; set; }
    public decimal Percentage { get; set; }
}
#endregion

public partial class Individu : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            await LoadData();
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion


    #region Inject, Cascading, Parameter
    [Inject] 
    NavigationManager Nav { get; set; }
    [Inject]
    private IMappingFundService _MappingFundService { get; set; }
    [Inject]
    private IMappingFundItemService _MappingFundItemService { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    #endregion

    #region Field Element
    private MudDataGrid<FundItemList> _TableFund;
    #endregion

    #region Field
    private bool IsExpanded = true;
    private bool _TableFundIsLoading = false;
    private List<FundItemList> _FundList = new();
    private LoggedUserInfoModel _LoggedUser = null;
    private bool _IsLoading = false;
    private bool _HasData = false;

    // Data untuk Information section
    private MappingFundResponse _MappingFundData = null;
    private string _EffectiveDateText = "-";
    private Guid _CurrentMappingFundId = Guid.Empty;
    private string _ParticipantName = "-";
    private string _ParticipantNumber = "-";
    private string _ProductName = "-";
    private string _RiskAppetiteText = "-";
    private string _CreatedDateText = "-";

    #endregion


    #region Method
    private void ToggleExpand()
    {
        IsExpanded = !IsExpanded;
        StateHasChanged();
    }
    
    private void NavigateToAddIndividu()
    {
        Nav.NavigateTo("/MappingFund/Add");
    }

    private async Task LoadData()
    {
        _IsLoading = true;
        StateHasChanged();

        try
        {
            var listRequest = new ListRequest
            {
                Start = 1,
                Length = 1,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("coreparticipantid", _LoggedUser.CoreParticipantId.ToString()),
                    new FilterRequest("participanttype", ParticipantType.Individu.ToString())
                },
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            var mappingFundRes = await _MappingFundService.List(listRequest);
            if (mappingFundRes.List.Count <= 0)
            {
                _HasData = false;
                _IsLoading = false;
                StateHasChanged();
                return;
            }

            if (mappingFundRes.Succeeded && mappingFundRes.List != null && mappingFundRes.List.Any())
            {
                _MappingFundData = mappingFundRes.List.First();
                
               
                _HasData = true;

                _EffectiveDateText = _MappingFundData.EffectiveDate?.ToString("dd MMMM yyyy") ?? "-";
                _ParticipantName = _MappingFundData.ParticipantName ?? "-";
                _RiskAppetiteText = _MappingFundData.RiskAppetite?.Value ?? "-";
                _CreatedDateText = _MappingFundData.CreatedAt.ToString("dd MMMM yyyy, HH:mm") + " " + (_MappingFundData.CreatedAt.Hour < 12 ? "AM" : "PM");
                _ProductName = _LoggedUser.ProductName ?? "-";
                _ParticipantNumber = _MappingFundData.ParticipantNumber;

                _CurrentMappingFundId = _MappingFundData.Id;
                
                if (_TableFund != null)
                {
                    await _TableFund.ReloadServerData();
                }
            }
            else
            {
                _HasData = false;
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data: {ex.Message}");
            _HasData = false;
        }
        finally
        {
            _IsLoading = false;
            StateHasChanged();
        }
    }

    private async Task<GridData<FundItemList>> GetDataTable(GridState<FundItemList> state)
    {
        var result = new GridData<FundItemList>
        {
            Items = [],
            TotalItems = 0
        };

        if (_CurrentMappingFundId == null)
            return result;

        _TableFundIsLoading = true;
        StateHasChanged();

        try
        {
            var listRequest = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("mappingfundid", _CurrentMappingFundId.ToString())
                },
                Sort = new SortRequest("createdat", SortTypeEnum.ASC)
            };

            if (state.SortDefinitions.Count > 0)
            {
                var obj = state.SortDefinitions.FirstOrDefault();
                listRequest.Sort = new SortRequest(obj.SortBy, obj.Descending ? SortTypeEnum.DESC : SortTypeEnum.ASC);
            }

            var fundItemsRes = await _MappingFundItemService.List(listRequest);

            if (fundItemsRes.Succeeded && fundItemsRes.List != null)
            {
                result.Items = fundItemsRes.List.Select((item, index) => new FundItemList
                {
                    No = (state.Page * state.PageSize) + index + 1,
                    Name = item.FundName ?? "-",
                    Description = item.FundDescription ?? "-",
                    Currency = item.FundCurrency?.Value ?? "-",
                    Risk = item.FundRisk?.Value ?? "-",
                    Percentage = item.Persentase ?? 0
                }).ToList();
                result.TotalItems = fundItemsRes.Count ?? 0;
            }
            else
            {
                _Snackbar.ShowError($"Gagal memuat fund items: {fundItemsRes.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat fund items: {ex.Message}");
        }
        finally
        {
            _TableFundIsLoading = false;
            StateHasChanged();
        }

        return result;
    }

    #endregion
}
