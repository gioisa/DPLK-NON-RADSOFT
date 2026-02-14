namespace Radsoft.DPLK.Front.App.Client.Pages.MappingFund.Component;

#region Object
public class MemberFundDetailDisplay
{
    public string FundName { get; set; }
    public string Description { get; set; }
    public string Currency { get; set; }
    public string Risk { get; set; }
    public decimal Percentage { get; set; }
}

public class MemberFundRowDisplay
{
    public int No { get; set; }
    public string DocumentNo { get; set; }
    public string Name { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public decimal TotalPercentage { get; set; }
    public StatusApproval Status { get; set; }
    public Guid MappingFundMemberId { get; set; }
    
    public List<MemberFundDetailDisplay> Funds { get; set; } = new();
}
#endregion

public partial class Perusahaan : ComponentBase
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
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IMappingFundService _MappingFundService { get; set; }
    [Inject]
    private IMappingFundItemService _MappingFundItemService { get; set; }
    [Inject]
    private IMappingFundMemberService _MappingFundMemberService { get; set; }
    [Inject]
    private IMappingFundMemberItemService _MappingFundMemberItemService { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    #endregion


    #region Field Element
    private MudDataGrid<FundItemList> _TableFundGroup;
    #endregion

    #region Field

    private LoggedUserInfoModel _LoggedUser = null;
    private bool _IsLoading = false;
    private bool _TableFundGroupIsLoading = false;
    private bool _HasData = true;
    private bool IsExpandedFund = true;
    private bool IsExpandedMember = true;

    // Data untuk Information section
    private MappingFundResponse _MappingFundData = null;
    private string _EffectiveDateText = "-";
    private Guid _CurrentMappingFundId = Guid.Empty;
    private string _ParticipantName = "-";
    private string _ParticipantNumber = "-";
    private string _ProductName = "-";
    private string _RiskAppetiteText = "-";
    private string _CreatedDateText = "-";

    // Data untuk Member section
    private List<MemberFundRowDisplay> _MemberFundList = new();
    private HashSet<MemberFundRowDisplay> _expandedRows = new();
    private int _currentPageMember = 1;
    #endregion


    #region Method
    private void ToggleExpand()
    {
        IsExpandedFund = !IsExpandedFund;
        StateHasChanged();
    }

    private void ToggleExpandMember()
    {
        IsExpandedMember = !IsExpandedMember;
        StateHasChanged();
    }

    private void NavigateToAddPerusahaan()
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
                    new FilterRequest("coreparticipantid", _LoggedUser.CoreGroupParticipantId.ToString()),
                    new FilterRequest("participanttype", ParticipantType.Group.ToString())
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

                await LoadMemberData();

                if (_TableFundGroup != null)
                {
                    await _TableFundGroup.ReloadServerData();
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

    private async Task LoadMemberData()
    {
        try
        {
            if (_CurrentMappingFundId == Guid.Empty)
                return;

            var memberListRequest = new ListRequest
            {
                Start = 1,
                Length = 1000,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("mappingfundid", _CurrentMappingFundId.ToString())
                },
                Sort = new SortRequest("createdat", SortTypeEnum.ASC)
            };

            var memberRes = await _MappingFundMemberService.List(memberListRequest);

            if (memberRes.Succeeded && memberRes.List != null && memberRes.List.Any())
            {
                _MemberFundList = new List<MemberFundRowDisplay>();

                foreach (var member in memberRes.List)
                {
                    var memberItemListRequest = new ListRequest
                    {
                        Start = 1,
                        Length = 1000,
                        Filter = new List<FilterRequest>
                        {
                            new FilterRequest("mappingfundmemberid", member.Id.ToString())
                        },
                        Sort = new SortRequest("createdat", SortTypeEnum.ASC)
                    };

                    var memberItemRes = await _MappingFundMemberItemService.List(memberItemListRequest);

                    var funds = new List<MemberFundDetailDisplay>();
                    decimal totalPercentage = 0;

                    if (memberItemRes.Succeeded && memberItemRes.List != null)
                    {
                        funds = memberItemRes.List.Select(item => new MemberFundDetailDisplay
                        {
                            FundName = item.FundName ?? "-",
                            Description = item.FundDescription ?? "-",
                            Currency = item.FundCurrency?.Value ?? "-",
                            Risk = item.FundRisk?.Value ?? "-",
                            Percentage = item.Persentase ?? 0
                        }).ToList();

                        totalPercentage = funds.Sum(f => f.Percentage);
                    }

                    _MemberFundList.Add(new MemberFundRowDisplay
                    {
                        No = _MemberFundList.Count + 1,
                        DocumentNo = "-",
                        Name = member.GroupParticipantMemberName ?? "-",
                        EffectiveDate = member.EffectiveDate,
                        TotalPercentage = totalPercentage,
                        MappingFundMemberId = member.Id,
                        Status = member.Status,
                        Funds = funds
                    });
                }
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data member: {ex.Message}");
        }
    }

    private void ToggleRow(MemberFundRowDisplay row)
    {
        if (_expandedRows.Contains(row))
            _expandedRows.Remove(row);
        else
            _expandedRows.Add(row);
        StateHasChanged();
    }

    private async Task ApproveMember(MemberFundRowDisplay row)
    {
        try
        {
            var request = new MappingFundMemberVerificationRequest
            {
                MappingFundMemberId = row.MappingFundMemberId,
                Status = StatusApproval.Approved
            };

            var res = await _MappingFundMemberService.Verification(request);

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Data member berhasil di-approve!");
                await LoadMemberData();
                StateHasChanged();
            }
            else
            {
                _Snackbar.ShowError($"Gagal approve member: {res.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat approve member: {ex.Message}");
        }
    }

    private async Task RejectMember(MemberFundRowDisplay row)
    {
        try
        {
            var request = new MappingFundMemberVerificationRequest
            {
                MappingFundMemberId = row.MappingFundMemberId,
                Status = StatusApproval.Rejected
            };

            var res = await _MappingFundMemberService.Verification(request);

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Data member berhasil di-reject!");
                await LoadMemberData();
                StateHasChanged();
            }
            else
            {
                _Snackbar.ShowError($"Gagal reject member: {res.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat reject member: {ex.Message}");
        }
    }
    private async Task<GridData<FundItemList>> GetDataTableGroup(GridState<FundItemList> state)
    {
        var result = new GridData<FundItemList>
        {
            Items = [],
            TotalItems = 0
        };

        if (_CurrentMappingFundId == Guid.Empty)
            return result;

        _TableFundGroupIsLoading = true;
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
            _TableFundGroupIsLoading = false;
            StateHasChanged();
        }

        return result;
    }

    #endregion

}
