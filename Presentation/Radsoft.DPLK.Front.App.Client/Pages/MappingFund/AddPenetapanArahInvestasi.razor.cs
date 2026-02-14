using Radsoft.DPLK.Front.App.Client.Services;
using System.Linq;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Radsoft.DPLK.Front.App.Client.Pages.MappingFund;

#region Object 
public class FundItem
{
    public int No { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Currency { get; set; }
    public string Risk { get; set; }
    public decimal Percentage { get; set; }
    public Guid? FundId { get; set; }
    public string MvRiskAppetite { get; set; }
    public long? CoreFundId { get; set; }
    
    public FundResponse FundData { get; set; }
}

public class MemberFundDetail
{
    public string FundName { get; set; }
    public string Description { get; set; }
    public string Currency { get; set; }
    public string Risk { get; set; }
    public decimal Percentage { get; set; }
    public Guid? FundId { get; set; }
    public string MvRiskAppetite { get; set; }
    public long? CoreFundId { get; set; }
    
    public FundResponse FundData { get; set; }
}

public class MemberFundRow
{
    public int No { get; set; }
    public string DocumentNo { get; set; }
    public string Name { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public decimal TotalPercentage { get; set; }
    public long? CoreGroupParticipantMemberId { get; set; }
    
    public GroupParticipantMemberResponse MemberData { get; set; }
    
    public List<MemberFundDetail> Funds { get; set; } = new();
}
#endregion

public partial class AddPenetapanArahInvestasi : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            await LoadParticipantName();
            
            if (_IsMemberMode)
            {
                await LoadExistingFundData();
            }
            else if (_IsCompanyMode)
            {
                await LoadExistingFundDataForCompany();
            }
            else if (_IsIndividuMode)
            {
                await LoadExistingFundDataForIndividu();
            }
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion


    #region Inject, Cascading, Parameter
    [Inject]
    private IJSRuntime JSRuntime { get; set; }
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    NavigationManager Nav { get; set; }
    [Inject]
    private IProductService _ProductService { get; set; }
    [Inject]
    private IParticipantService _ParticipantService { get; set; }
    [Inject]
    private IDialogService _DialogService { get; set; }
    [Inject]
    private IMappingFundService _MappingFundService { get; set; }
    [Inject]
    private IMappingFundItemService _MappingFundItemService { get; set; }
    [Inject]
    private IMappingFundMemberService _MappingFundMemberService { get; set; }
    [Inject]
    private IMappingFundMemberItemService _MappingFundMemberItemService { get; set; }
    [Inject]
    private IGroupParticipantService _GroupParticipantService { get; set; }
    [Inject]
    private IFundService _FundService { get; set; }

    #endregion

    #region Element

    private MudForm _Form;
    private MudDataGrid<FundItem> _TableFund;
    #endregion

    #region Field 

    //Set data user login
    private LoggedUserInfoModel _LoggedUser = null;

    //Initialize form and table
    private bool _FormIsValid;
    private bool _FormIsLoading = false;
    private ParticipantMiniInfoResponse _ParticipantInfo = new();

    private ProductResponse _SelectedProduct = null;
    private DateTime? TanggalEfektifForm = DateTime.Today;

    private FundResponse _FundReference = null;
    private decimal _TotalPercentage = 0;


    // Fund section
    private string _PercentageError = string.Empty;
    private decimal? _Percentage;
    private List<FundItem> _FundList = new();

    // Member Fund section
    private GroupParticipantMemberResponse _SelectedMemberForFund = null;
    private DateTime? TanggalEfektifMember = DateTime.Today;
    private FundResponse _FundReferenceForMember = null;
    private decimal? _PercentageMember;
    private string _PercentageMemberError = string.Empty;
    private List<MemberFundRow> _MemberFundList = new();
    private HashSet<MemberFundRow> _expandedRows = new();
    private int _currentPageMember = 1;
    
    // Untuk edit fund di dalam member
    private MemberFundRow _EditingMemberRow = null;
    private MemberFundDetail _EditingFundDetail = null;

    // Untuk mode Member (load existing fund data)
    private Guid? _ExistingMappingFundId = null;
    private bool _IsMemberMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic;
    private bool _IsCompanyMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic;
    private bool _IsIndividuMode => _LoggedUser != null && _LoggedUser.ParticipantType == ParticipantType.Individu;
    #endregion

    #region Method

    #region Helper
    private async Task LogJsonToConsole(string label, object data)
    {
        try
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            await JSRuntime.InvokeVoidAsync("console.log", $"[{label}]", json);
        }
        catch (Exception ex)
        {
            await JSRuntime.InvokeVoidAsync("console.error", $"Error serializing {label}:", ex.Message);
        }
    }

    private async Task LoadProductFromUserProductName()
    {
        if (string.IsNullOrEmpty(_LoggedUser?.ProductName))
            return;

        var productListRequest = new ListRequest
        {
            Start = 1,
            Length = 100,
            Filter = new List<FilterRequest>
            {
                new FilterRequest("name", _LoggedUser.ProductName)
            },
            Sort = new SortRequest("name", SortTypeEnum.ASC)
        };

        var productRes = await _ProductService.List(productListRequest);
        if (productRes.Succeeded && productRes.List != null && productRes.List.Any())
        {
            _SelectedProduct = productRes.List.FirstOrDefault(p => 
                p.Name?.Trim().Equals(_LoggedUser.ProductName.Trim(), StringComparison.OrdinalIgnoreCase) == true
            ) ?? productRes.List.First();
        }
    }

    private async Task<FundResponse> LoadFundDataByCoreFundId(long? coreFundId, MappingFundItemResponse item)
    {
        if (!coreFundId.HasValue)
            return null;

        var fundListRequest = new ListRequest
        {
            Start = 1,
            Length = 1,
            Filter = new List<FilterRequest>
            {
                new FilterRequest("corefundid", coreFundId.Value.ToString())
            }
        };

        var fundRes = await _FundService.List(fundListRequest);
        if (fundRes.Succeeded && fundRes.List != null && fundRes.List.Any())
        {
            return fundRes.List.First();
        }

        // Jika query gagal, buat temporary FundResponse
        return new FundResponse
        {
            Id = Guid.Empty,
            CoreFundId = coreFundId.Value,
            Name = item.FundName ?? string.Empty,
            Description = item.FundDescription ?? string.Empty,
            Currency = item.FundCurrency,
            RiskAppetite = item.FundRisk,
            FundType = item.FundType,
            Status = StatusApproval.Approved
        };
    }

    private async Task<FundResponse> LoadFundDataByCoreFundIdFromMemberItem(long? coreFundId, MappingFundMemberItemResponse item)
    {
        if (!coreFundId.HasValue)
            return null;

        var fundListRequest = new ListRequest
        {
            Start = 1,
            Length = 1,
            Filter = new List<FilterRequest>
            {
                new FilterRequest("corefundid", coreFundId.Value.ToString())
            }
        };

        var fundRes = await _FundService.List(fundListRequest);
        if (fundRes.Succeeded && fundRes.List != null && fundRes.List.Any())
        {
            return fundRes.List.First();
        }

        // Jika query gagal, buat temporary FundResponse
        return new FundResponse
        {
            Id = Guid.Empty,
            CoreFundId = coreFundId.Value,
            Name = item.FundName ?? string.Empty,
            Description = item.FundDescription ?? string.Empty,
            Currency = item.FundCurrency,
            RiskAppetite = item.FundRisk,
            FundType = item.FundType,
            Status = StatusApproval.Approved
        };
    }

    private async Task<MappingFundResponse> LoadLatestMappingFund(long? coreParticipantId, ParticipantType participantType)
    {
        var listRequest = new ListRequest
        {
            Start = 1,
            Length = 1,
            Filter = new List<FilterRequest>
            {
                new FilterRequest("coreparticipantid", coreParticipantId.ToString()),
                new FilterRequest("participanttype", participantType.ToString())
            },
            Sort = new SortRequest("createdat", SortTypeEnum.DESC)
        };

        var mappingFundRes = await _MappingFundService.List(listRequest);
        if (mappingFundRes.Succeeded && mappingFundRes.List != null && mappingFundRes.List.Any())
        {
            return mappingFundRes.List.First();
        }

        return null;
    }

    private async Task<List<FundItem>> LoadFundItemsWithFundData(Guid mappingFundId)
    {
        var fundItemListRequest = new ListRequest
        {
            Start = 1,
            Length = 1000,
            Filter = new List<FilterRequest>
            {
                new FilterRequest("mappingfundid", mappingFundId.ToString())
            },
            Sort = new SortRequest("createdat", SortTypeEnum.ASC)
        };

        var fundItemsRes = await _MappingFundItemService.List(fundItemListRequest);
        if (!fundItemsRes.Succeeded || fundItemsRes.List == null || !fundItemsRes.List.Any())
            return new List<FundItem>();

        var fundList = new List<FundItem>();
        foreach (var item in fundItemsRes.List)
        {
            var fundData = await LoadFundDataByCoreFundId(item.CoreFundId, item);

            fundList.Add(new FundItem
            {
                No = fundList.Count + 1,
                Name = item.FundName ?? "-",
                Description = item.FundDescription ?? "-",
                Currency = item.FundCurrency?.Value ?? "-",
                Risk = item.FundRisk?.Value ?? "-",
                Percentage = item.Persentase ?? 0,
                CoreFundId = item.CoreFundId,
                FundData = fundData,
                MvRiskAppetite = item.FundRisk?.Code ?? string.Empty
            });
        }

        return fundList;
    }

    private async Task<GroupParticipantMemberResponse> LoadMemberDataByCoreGroupParticipantMemberId(long? coreGroupParticipantMemberId)
    {
        if (!coreGroupParticipantMemberId.HasValue)
            return null;

        var groupMemberListRequest = new ListRequest
        {
            Start = 1,
            Length = 1,
            Filter = new List<FilterRequest>
            {
                new FilterRequest("coregroupparticipantmemberid", coreGroupParticipantMemberId.Value.ToString())
            }
        };

        var groupMemberRes = await _GroupParticipantService.MemberList(groupMemberListRequest);
        if (groupMemberRes.Succeeded && groupMemberRes.List != null && groupMemberRes.List.Any())
        {
            return groupMemberRes.List.First();
        }

        return null;
    }
    #endregion

    #region Navigation
    private void NavigateToMappingFund()
    {
        Nav.NavigateTo("/MappingFund");
    }
    #endregion

    #region Participant
    private async Task LoadParticipantName()
    {
        if (_LoggedUser == null)
            return;

        try
        {
            if (_LoggedUser.ParticipantType == ParticipantType.Individu && !_LoggedUser.IsPic)
            {
                var res = await _ParticipantService.GetMiniInfo(_LoggedUser.CoreParticipantId);

                if (res.Succeeded && res.Data != null)
                {
                    _ParticipantInfo = res.Data;
                }
                else
                {
                    _Snackbar.ShowError($"Gagal mengambil data participant: {res.GetErrorMessage()}");
                }
            }
            else if (_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
            {
                if (_LoggedUser.CoreParticipantId > 0)
                {
                    var participantRes = await _ParticipantService.GetMiniInfo(_LoggedUser.CoreParticipantId);
                    if (participantRes.Succeeded && participantRes.Data != null)
                    {
                        _ParticipantInfo = participantRes.Data;
                    }
                }

                var groupRes = await _GroupParticipantService.GetMiniInfo(_LoggedUser.CoreGroupParticipantId);

                if (groupRes.Succeeded && groupRes.Data != null)
                {
                    if (_ParticipantInfo == null)
                    {
                        _ParticipantInfo = new ParticipantMiniInfoResponse();
                    }
                    _ParticipantInfo.Name = groupRes.Data.Name;
                    _ParticipantInfo.RiskProfileName = groupRes.Data.RiskProfileName;
                }
                else
                {
                    _Snackbar.ShowError($"Gagal mengambil data group participant: {groupRes.GetErrorMessage()}");
                }
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Error: {ex.Message}");
        }
         
        StateHasChanged();
    }

    private async Task LoadExistingFundData()
    {
        try
        {
            if (_LoggedUser == null || _LoggedUser.CoreGroupParticipantId == 0)
                return;

            await LoadProductFromUserProductName();

            var mappingFund = await LoadLatestMappingFund(_LoggedUser.CoreGroupParticipantId, ParticipantType.Group);
            if (mappingFund == null)
                return;

            _ExistingMappingFundId = mappingFund.Id;
            TanggalEfektifForm = DateTime.Today;

            // Untuk member mode, FundList tidak perlu FundData (hanya untuk display)
            var fundItemListRequest = new ListRequest
            {
                Start = 1,
                Length = 1000,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("mappingfundid", mappingFund.Id.ToString())
                },
                Sort = new SortRequest("createdat", SortTypeEnum.ASC)
            };

            var fundItemsRes = await _MappingFundItemService.List(fundItemListRequest);
            if (fundItemsRes.Succeeded && fundItemsRes.List != null)
            {
                _FundList = fundItemsRes.List.Select((item, index) => new FundItem
                {
                    No = index + 1,
                    Name = item.FundName ?? "-",
                    Description = item.FundDescription ?? "-",
                    Currency = item.FundCurrency?.Value ?? "-",
                    Risk = item.FundRisk?.Value ?? "-",
                    Percentage = item.Persentase ?? 0,
                    CoreFundId = item.CoreFundId
                }).ToList();

                CalculateTotalPercentage();
            }

            var memberListRequest = new ListRequest
            {
                Start = 1,
                Length = 1000,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("coregroupparticipantid", _LoggedUser.CoreGroupParticipantId.ToString())
                },
                Sort = new SortRequest("name", SortTypeEnum.ASC)
            };

            var memberRes = await _GroupParticipantService.MemberList(memberListRequest);
            if (memberRes.Succeeded && memberRes.List != null)
            {
                _SelectedMemberForFund = memberRes.List.FirstOrDefault(m => m.CoreGroupParticipantMemberId == _LoggedUser.CoreGroupParticipantMemberId);
            }

            await LoadExistingMemberData();
            StateHasChanged();
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data fund: {ex.Message}");
        }
    }

    private async Task LoadExistingMemberData()
    {
        try
        {
            if (!_ExistingMappingFundId.HasValue || _LoggedUser == null)
                return;

            var memberListRequest = new ListRequest
            {
                Start = 1,
                Length = 1000,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("mappingfundid", _ExistingMappingFundId.Value.ToString())
                },
                Sort = new SortRequest("createdat", SortTypeEnum.ASC)
            };

            var memberRes = await _MappingFundMemberService.List(memberListRequest);

            if (memberRes.Succeeded && memberRes.List != null && memberRes.List.Any())
            {
                var filteredMembers = memberRes.List.Where(m => 
                    m.CoreGroupParticipantMemberId == _LoggedUser.CoreGroupParticipantMemberId
                ).ToList();

                _MemberFundList = new List<MemberFundRow>();

                foreach (var member in filteredMembers)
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

                    var funds = new List<MemberFundDetail>();
                    decimal totalPercentage = 0;

                    if (memberItemRes.Succeeded && memberItemRes.List != null)
                    {
                        foreach (var item in memberItemRes.List)
                        {
                            var fundData = await LoadFundDataByCoreFundIdFromMemberItem(item.CoreFundId, item);

                            funds.Add(new MemberFundDetail
                            {
                                FundName = item.FundName ?? "-",
                                Description = item.FundDescription ?? "-",
                                Currency = item.FundCurrency?.Value ?? "-",
                                Risk = item.FundRisk?.Value ?? "-",
                                Percentage = item.Persentase ?? 0,
                                CoreFundId = item.CoreFundId,
                                FundData = fundData,
                                MvRiskAppetite = item.FundRisk?.Code ?? string.Empty
                            });
                        }

                        totalPercentage = funds.Sum(f => f.Percentage);
                    }

                    _MemberFundList.Add(new MemberFundRow
                    {
                        No = _MemberFundList.Count + 1,
                        DocumentNo = "-",
                        Name = member.GroupParticipantMemberName ?? "-",
                        EffectiveDate = member.EffectiveDate,
                        TotalPercentage = totalPercentage,
                        CoreGroupParticipantMemberId = member.CoreGroupParticipantMemberId,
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

    private async Task LoadExistingFundDataForCompany()
    {
        try
        {
            if (_LoggedUser == null || !_IsCompanyMode || _LoggedUser.CoreGroupParticipantId == 0)
                return;

            var mappingFund = await LoadLatestMappingFund(_LoggedUser.CoreGroupParticipantId, ParticipantType.Group);
            if (mappingFund == null)
                return;

            _ExistingMappingFundId = mappingFund.Id;
            
            await LoadProductFromUserProductName();
            TanggalEfektifForm = DateTime.Today;

            _FundList = await LoadFundItemsWithFundData(mappingFund.Id);
            CalculateTotalPercentage();

            await LoadExistingMemberDataForCompany(mappingFund.Id);
            StateHasChanged();
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data fund: {ex.Message}");
        }
    }

    private async Task LoadExistingMemberDataForCompany(Guid mappingFundId)
    {
        try
        {
            if (_LoggedUser == null || _LoggedUser.CoreGroupParticipantId == 0)
                return;

            var memberListRequest = new ListRequest
            {
                Start = 1,
                Length = 1000,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("mappingfundid", mappingFundId.ToString())
                },
                Sort = new SortRequest("createdat", SortTypeEnum.ASC)
            };

            var memberRes = await _MappingFundMemberService.List(memberListRequest);

            if (memberRes.Succeeded && memberRes.List != null && memberRes.List.Any())
            {
                _MemberFundList = new List<MemberFundRow>();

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

                    var funds = new List<MemberFundDetail>();
                    decimal totalPercentage = 0;

                    if (memberItemRes.Succeeded && memberItemRes.List != null)
                    {
                        foreach (var item in memberItemRes.List)
                        {
                            var fundData = await LoadFundDataByCoreFundIdFromMemberItem(item.CoreFundId, item);

                            funds.Add(new MemberFundDetail
                            {
                                FundName = item.FundName ?? "-",
                                Description = item.FundDescription ?? "-",
                                Currency = item.FundCurrency?.Value ?? "-",
                                Risk = item.FundRisk?.Value ?? "-",
                                Percentage = item.Persentase ?? 0,
                                CoreFundId = item.CoreFundId,
                                FundData = fundData,
                                MvRiskAppetite = item.FundRisk?.Code ?? string.Empty
                            });
                        }

                        totalPercentage = funds.Sum(f => f.Percentage);
                    }

                    var memberData = await LoadMemberDataByCoreGroupParticipantMemberId(member.CoreGroupParticipantMemberId);
                    
                    // Jika query Member gagal, buat temporary GroupParticipantMemberResponse
                    if (memberData == null && member.CoreGroupParticipantMemberId.HasValue)
                    {
                        memberData = new GroupParticipantMemberResponse
                        {
                            CoreGroupParticipantMemberId = member.CoreGroupParticipantMemberId.Value,
                            Name = member.GroupParticipantMemberName ?? string.Empty,
                            DocumentNo = "-",
                            Nip = string.Empty
                        };
                    }

                    _MemberFundList.Add(new MemberFundRow
                    {
                        No = _MemberFundList.Count + 1,
                        DocumentNo = memberData?.DocumentNo ?? "-",
                        Name = member.GroupParticipantMemberName ?? memberData?.Name ?? "-",
                        EffectiveDate = member.EffectiveDate,
                        TotalPercentage = totalPercentage,
                        CoreGroupParticipantMemberId = member.CoreGroupParticipantMemberId,
                        MemberData = memberData,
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

    private async Task LoadExistingFundDataForIndividu()
    {
        try
        {
            if (_LoggedUser == null || !_IsIndividuMode || _LoggedUser.CoreParticipantId == 0)
                return;

            var mappingFund = await LoadLatestMappingFund(_LoggedUser.CoreParticipantId, ParticipantType.Individu);
            if (mappingFund == null)
                return;

            _ExistingMappingFundId = mappingFund.Id;
            
            await LoadProductFromUserProductName();
            TanggalEfektifForm = DateTime.Today;

            _FundList = await LoadFundItemsWithFundData(mappingFund.Id);
            CalculateTotalPercentage();

            StateHasChanged();
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat memuat data fund: {ex.Message}");
        }
    }
    #endregion

    #region Product
    private async Task<IEnumerable<ProductResponse>> SearchProduct(string value, CancellationToken cancellationToken)
    {
        List<ProductResponse> result = [];
        try
        {

            var req = new ListRequest
            {
                Start = 1,
                Length = 11,
                Filter =
                [
                    new FilterRequest("status", StatusApproval.Approved.ToString()),
                    new FilterRequest("participanttype2", _LoggedUser.ParticipantType.ToString())
                ],
                Sort = new SortRequest("name", SortTypeEnum.ASC)
            };

            if (!string.IsNullOrEmpty(value))
                req.Filter.Add(new FilterRequest("search", value));

            var res = await _ProductService.List(req);

            if (res.Succeeded)
                result = res.List;
            else
                _Snackbar.ShowError($"Something went wrong while request at SearchProduct :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at SearchProduct :: {ex.Message}");
        }
        return result;
    }
    #endregion

    #region Member Search
    private async Task<IEnumerable<GroupParticipantMemberResponse>> SearchMember(string value, CancellationToken cancellationToken)
    {
        List<GroupParticipantMemberResponse> result = [];
        try
        {
            if (_LoggedUser == null || _LoggedUser.CoreGroupParticipantId == 0)
            {
                return result;
            }

            var req = new ListRequest
            {
                Start = 1,
                Length = 11,
                Filter =
                [
                    new FilterRequest("coregroupparticipantid", _LoggedUser.CoreGroupParticipantId.ToString())
                ],
                Sort = new SortRequest("name", SortTypeEnum.ASC)
            };

            if (!string.IsNullOrEmpty(value))
                req.Filter.Add(new FilterRequest("search", value));

            var res = await _GroupParticipantService.MemberList(req);

            if (res.Succeeded)
                result = res.List;
            else
                _Snackbar.ShowError($"Something went wrong while request at SearchMember :: {res.GetErrorMessage()}");
            }
            catch (Exception ex)
            {
            _Snackbar.ShowError($"Something went wrong at SearchMember :: {ex.Message}");
            }
        return result;
        }
    #endregion

    #region Fund
    private void OnClearReferenceFund(bool isMember)
    {
        if (!isMember)
            _FundReference = null;

        StateHasChanged();
    }

    private async Task ShowDialogReferenceFund(bool isMember)
    {
        List<string> riskAppetite = [];
        var riskProfile = ConvertDataRisk(_ParticipantInfo.RiskProfileName);
        if (riskProfile == "High")
            riskAppetite.Add("High");

        if (riskProfile == "Medium" || riskProfile == "High")
            riskAppetite.Add("Medium");

        if (riskProfile == "Low" || riskProfile == "Medium" || riskProfile == "High")
            riskAppetite.Add("Low");

        List<FilterRequest> filters =
        [
            new FilterRequest("mvriskappetitenames", JsonSerializer.Serialize(riskAppetite))
        ];
        var param = new DialogParameters
        {
            { "Filters", filters }
        };
        var dialog = await _DialogService.ShowAsync<DialogFundReference>("Fund Referensi", param, DialogWidth.LG);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            var dataFund = dialogResult.Data as FundResponse;
            if (!isMember)
                _FundReference = dataFund;

            StateHasChanged();
        }
    }

    private string ConvertDataRisk(string investmentPackage) => investmentPackage switch
    {
        "Konservatif" => "Low",
        "Moderat" => "Medium",
        "Agresif" => "High",
        _ => string.Empty
    }; 

    private void AddFund()
    {
        if (_FundReference == null)
        {
            _Snackbar.ShowError("Fund harus dipilih!");
            return;
        }

        if (!_Percentage.HasValue || _Percentage.Value <= 0)
        {
            _Snackbar.ShowError("Persentase harus diisi!");
            return;
        }

        if (_TotalPercentage >= 100)
        {
            _Snackbar.ShowError("Total persentase sudah mencapai 100%! Tidak bisa menambah fund lagi.");
            return;
        }

        var newTotal = _TotalPercentage + _Percentage.Value;
        if (newTotal > 100)
        {
            var maxAllowed = 100 - _TotalPercentage;
            _Snackbar.ShowError($"Total persentase melebihi 100%! Maksimal yang bisa ditambahkan adalah {maxAllowed:F0}%.");
            return;
        }

        if (_FundList.Any(x => x.CoreFundId == _FundReference.CoreFundId))
        {
            _Snackbar.ShowWarning("Fund ini sudah ditambahkan!");
            return;
        }

        var newFund = new FundItem
        {
            No = _FundList.Count + 1,
            Name = _FundReference.Name ?? string.Empty,
            Description = _FundReference.Description ?? string.Empty,
            Currency = _FundReference.Currency?.Value ?? string.Empty,
            Risk = _FundReference.RiskAppetite?.Value ?? string.Empty,
            Percentage = _Percentage.Value,
            
            FundId = _FundReference.Id,
            MvRiskAppetite = _FundReference.RiskAppetite?.Code ?? string.Empty,
            CoreFundId = _FundReference.CoreFundId,
            
            FundData = _FundReference
        };

        _FundList.Add(newFund);
        CalculateTotalPercentage();

        _FundReference = null;
        _Percentage = null;
        _PercentageError = string.Empty;

        StateHasChanged();
    }

    private void EditFund(FundItem item)
    {
        _FundReference = item.FundData; 
        _Percentage = item.Percentage;
        
        _FundList.Remove(item);
        
        for (int i = 0; i < _FundList.Count; i++)
        {
            _FundList[i].No = i + 1;
        }
        
        CalculateTotalPercentage();
        StateHasChanged();
    }

    private void DeleteFund(FundItem item)
    {
        _FundList.Remove(item);
        
        for (int i = 0; i < _FundList.Count; i++)
        {
            _FundList[i].No = i + 1;
        }
        
        CalculateTotalPercentage();
        StateHasChanged();
    }

    private void CalculateTotalPercentage()
    {
        _TotalPercentage = _FundList.Sum(x => x.Percentage);
    }

    private void OnPercentageChanged(decimal? value)
    {
        if (value.HasValue)
        {
            if (value.Value > 100)
            {
                _PercentageError = "Persentase tidak boleh lebih dari 100%";
                _Percentage = 100;
                _Snackbar.ShowWarning("Persentase maksimal adalah 100%");
            }
            else if (value.Value < 1)
            {
                _PercentageError = "Persentase tidak boleh 0% atau kurang dari 1%";
                _Percentage = 1;
                _Snackbar.ShowWarning("Persentase minimal adalah 1%");
            }
            else
            {
                var newTotal = _TotalPercentage + value.Value;
                if (newTotal > 100)
                {
                    var maxAllowed = 100 - _TotalPercentage;
                    _PercentageError = $"Total persentase tidak boleh melebihi 100%! Maksimal yang bisa ditambahkan adalah {maxAllowed:F0}%.";
                    _Percentage = value.Value; 
                }
                else
                {
                    _Percentage = value.Value;
                    _PercentageError = string.Empty; 
                }
            }
        }
        else
        {
            _Percentage = null;
            _PercentageError = string.Empty;
        }
        
        StateHasChanged();
    }
    #endregion

    #region Submit
    private async Task SubmitForm()
    {
        if (_IsMemberMode)
        {
            await SubmitFormMember();
        }
        else
        {
            await SubmitFormNormal();
        }
    }

    private async Task SubmitFormMember()
    {
        if (!TanggalEfektifMember.HasValue)
        {
            _Snackbar.ShowError("Tanggal Efektif harus diisi!");
            return;
        }

        if (_MemberFundList == null || _MemberFundList.Count == 0)
        {
            _Snackbar.ShowError("Minimal harus ada 1 fund yang ditambahkan untuk member!");
            return;
        }

        var memberRow = _MemberFundList.FirstOrDefault(m => m.CoreGroupParticipantMemberId == _LoggedUser.CoreGroupParticipantMemberId);
        if (memberRow == null)
        {
            _Snackbar.ShowError("Data member tidak ditemukan!");
            return;
        }

        if (memberRow.TotalPercentage != 100)
        {
            _Snackbar.ShowError($"Total persentase harus tepat 100%! Saat ini total: {memberRow.TotalPercentage:F0}%");
            return;
        }

        if (!_ExistingMappingFundId.HasValue)
        {
            _Snackbar.ShowError("Data MappingFund tidak ditemukan!");
            return;
        }

        _FormIsLoading = true;
        StateHasChanged();

        try
        {
            var memberRequest = new MappingFundMemberWithItemsRequest
            {
                CoreGroupParticipantMemberId = _LoggedUser.CoreGroupParticipantMemberId,
                EffectiveDate = TanggalEfektifMember,
                MappingFundId = _ExistingMappingFundId,
                Items = memberRow.Funds.Select(fund => new MappingFundMemberItemRequest
                {
                    CoreFundId = fund.CoreFundId,
                    Persentase = (int)fund.Percentage
                }).ToList()
            };

            var res = await _MappingFundMemberService.AddWithItems(memberRequest);

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Data berhasil disimpan!");
                await Task.Delay(1000);
                NavigateToMappingFund();
            }
            else
            {
                _Snackbar.ShowError($"Gagal menyimpan data: {res.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat menyimpan data: {ex.Message}");
        }
        finally
        {
            _FormIsLoading = false;
            StateHasChanged();
        }
    }

    private async Task SubmitFormNormal()
    {
        await _Form.Validate();
        if (!_FormIsValid)
        {
            _Snackbar.ShowError("Form belum valid! Silakan periksa kembali.");
            return;
        }

        if (_SelectedProduct == null)
        {
            _Snackbar.ShowError("Produk harus dipilih!");
            return;
        }

        if (!TanggalEfektifForm.HasValue)
        {
            _Snackbar.ShowError("Tanggal Efektif harus diisi!");
            return;
        }

        if (_FundList == null || _FundList.Count == 0)
        {
            _Snackbar.ShowError("Minimal harus ada 1 fund yang ditambahkan!");
            return;
        }

        if (_TotalPercentage != 100)
        {
            _Snackbar.ShowError($"Total persentase harus tepat 100%! Saat ini total: {_TotalPercentage:F0}%");
            return;
        }

        _FormIsLoading = true;
        StateHasChanged();

        try
        {
            var items = _FundList.Select(fund => new MappingFundItemRequest
            {
                CoreFundId = fund.CoreFundId,
                Persentase = (int)fund.Percentage,
                MappingFundId = null 
            }).ToList();

            var memberItems = _MemberFundList.Select(member => new MappingFundMemberWithItemsRequest
            {
                CoreGroupParticipantMemberId = member.CoreGroupParticipantMemberId,
                EffectiveDate = member.EffectiveDate,
                Items = [.. member.Funds.Select(fund => new MappingFundMemberItemRequest
                {
                    CoreFundId = fund.CoreFundId,
                    Persentase = (int)fund.Percentage,
                })]
            }).ToList();

            string riskAppetiteCode = string.Empty;
            if (_FundList.Count > 0 && !string.IsNullOrEmpty(_FundList[0].MvRiskAppetite))
            {
                riskAppetiteCode = _FundList[0].MvRiskAppetite;
            }
            else if (!string.IsNullOrEmpty(_ParticipantInfo.RiskProfileName))
            {
                var riskProfile = ConvertDataRisk(_ParticipantInfo.RiskProfileName);
                riskAppetiteCode = riskProfile;
            }

            long? coreParticipantId = null;
            if (_LoggedUser != null)
            {
                if (_LoggedUser.ParticipantType == ParticipantType.Individu)
                {
                    coreParticipantId = _LoggedUser.CoreParticipantId;
                }
                else if (_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
                {
                    coreParticipantId = _LoggedUser.CoreGroupParticipantId;
                } else if (_LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic)
                {
                    coreParticipantId = _LoggedUser.CoreParticipantId;
                }
            }

            var request = new MappingFundRequest
            {
                CoreParticipantId = coreParticipantId,
                EffectiveDate = TanggalEfektifForm,
                RiskAppetiteCode = riskAppetiteCode,
                ParticipantType = _LoggedUser?.ParticipantType ?? ParticipantType.Individu,
                IsPIC = _LoggedUser?.IsPic ?? false,
                Items = items,
                Members = memberItems
            };
            var res = await _MappingFundService.Add(request);

            if (res.Succeeded)
            {
                _Snackbar.ShowSuccess("Data berhasil disimpan!");
                await Task.Delay(1000);
                NavigateToMappingFund();
            }
            else
            {
                _Snackbar.ShowError($"Gagal menyimpan data: {res.GetErrorMessage()}");
            }
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Terjadi kesalahan saat menyimpan data: {ex.Message}");
        }
        finally
        {
            _FormIsLoading = false;
            StateHasChanged();
        }
    }
    #endregion

    #region Member Fund
    private async Task ShowDialogReferenceMember()
    {
        if (_LoggedUser == null || _LoggedUser.CoreGroupParticipantId == 0)
        {
            _Snackbar.ShowError("Data group participant tidak ditemukan!");
            return;
        }

        var dialogParam = new DialogParameters
        {
            ["Filters"] = new List<FilterRequest>
            {
                new("coregroupparticipantid", $"{_LoggedUser.CoreGroupParticipantId}")
            }
        };
        var dialog = await _DialogService.ShowAsync<DialogParticipantMemberReference>("Pilih Member", dialogParam, DialogWidth.XL);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            _SelectedMemberForFund = dialogResult.Data as GroupParticipantMemberResponse;
            StateHasChanged();
        }
    }

    private void OnClearReferenceMember()
    {
        _SelectedMemberForFund = null;
        StateHasChanged();
    }

    private async Task ShowDialogReferenceFundMember()
    {
        List<string> riskAppetite = [];
        if (_SelectedMemberForFund != null)
        {
            riskAppetite.AddRange(new[] { "Low", "Medium", "High" });
        }
        else
        {
            riskAppetite.AddRange(new[] { "Low", "Medium", "High" });
        }

        List<FilterRequest> filters =
        [
            new FilterRequest("mvriskappetitenames", JsonSerializer.Serialize(riskAppetite))
        ];
        var param = new DialogParameters
        {
            { "Filters", filters }
        };
        var dialog = await _DialogService.ShowAsync<DialogFundReference>("Fund Referensi", param, DialogWidth.LG);
        var dialogResult = await dialog.Result;
        if (!dialogResult.Canceled)
        {
            var dataFund = dialogResult.Data as FundResponse;
            _FundReferenceForMember = dataFund;
            StateHasChanged();
        }
    }

    private void OnClearReferenceFundMember()
    {
        _FundReferenceForMember = null;
        StateHasChanged();
    }

    private void OnPercentageMemberChanged(decimal? value)
    {
        if (value.HasValue)
        {
            if (value.Value > 100)
            {
                _PercentageMemberError = "Persentase tidak boleh lebih dari 100%";
                _PercentageMember = 100;
                _Snackbar.ShowWarning("Persentase maksimal adalah 100%");
            }
            else if (value.Value < 1)
            {
                _PercentageMemberError = "Persentase tidak boleh 0% atau kurang dari 1%";
                _PercentageMember = 1;
                _Snackbar.ShowWarning("Persentase minimal adalah 1%");
            }
            else
            {
                if (_EditingMemberRow != null && _EditingFundDetail != null)
                {
                    var currentTotal = _EditingMemberRow.TotalPercentage - _EditingFundDetail.Percentage;
                    var newTotal = currentTotal + value.Value;
                    if (newTotal > 100)
                    {
                        var maxAllowed = 100 - currentTotal;
                        _PercentageMemberError = $"Total persentase untuk member ini tidak boleh melebihi 100%! Maksimal yang bisa ditambahkan adalah {maxAllowed:F0}%.";
                        _PercentageMember = value.Value;
                    }
                    else
                    {
                        _PercentageMember = value.Value;
                        _PercentageMemberError = string.Empty;
                    }
                }
                else if (_SelectedMemberForFund != null && TanggalEfektifMember.HasValue)
                {
                    var existingMemberRow = _MemberFundList.FirstOrDefault(x => 
                        x.CoreGroupParticipantMemberId == _SelectedMemberForFund.CoreGroupParticipantMemberId &&
                        x.EffectiveDate?.Date == TanggalEfektifMember.Value.Date);
                    
                    if (existingMemberRow != null)
                    {
                        var memberTotal = existingMemberRow.TotalPercentage;
                        var newTotal = memberTotal + value.Value;
                        if (newTotal > 100)
                        {
                            var maxAllowed = 100 - memberTotal;
                            _PercentageMemberError = $"Total persentase untuk member ini tidak boleh melebihi 100%! Maksimal yang bisa ditambahkan adalah {maxAllowed:F0}%.";
                            _PercentageMember = value.Value;
                        }
                        else
                        {
                            _PercentageMember = value.Value;
                            _PercentageMemberError = string.Empty;
                        }
                    }
                    else
                    {
                        if (value.Value > 100)
                        {
                            _PercentageMemberError = "Persentase tidak boleh lebih dari 100%";
                            _PercentageMember = 100;
                        }
                        else
                        {
                            _PercentageMember = value.Value;
                            _PercentageMemberError = string.Empty;
                        }
                    }
                }
                else
                {
                    _PercentageMember = value.Value;
                    _PercentageMemberError = string.Empty;
                }
            }
        }
        else
        {
            _PercentageMember = null;
            _PercentageMemberError = string.Empty;
        }

        StateHasChanged();
    }

    private void AddFundMember()
    {
        if (_IsMemberMode && _SelectedMemberForFund == null)
        {
            _Snackbar.ShowError("Data member tidak ditemukan!");
            return;
        }

        if (!_IsMemberMode && _SelectedMemberForFund == null)
        {
            _Snackbar.ShowError("Member harus dipilih!");
            return;
        }

        if (_IsMemberMode && _SelectedMemberForFund.CoreGroupParticipantMemberId != _LoggedUser.CoreGroupParticipantMemberId)
        {
            _Snackbar.ShowError("Anda hanya bisa mengisi data untuk member Anda sendiri!");
            return;
        }

        if (!TanggalEfektifMember.HasValue)
        {
            _Snackbar.ShowError("Tanggal Efektif harus diisi!");
            return;
        }

        if (_FundReferenceForMember == null)
        {
            _Snackbar.ShowError("Fund harus dipilih!");
            return;
        }

        if (!_PercentageMember.HasValue || _PercentageMember.Value <= 0)
        {
            _Snackbar.ShowError("Persentase harus diisi!");
            return;
        }

        var existingMemberRow = _MemberFundList.FirstOrDefault(x => 
            x.CoreGroupParticipantMemberId == _SelectedMemberForFund.CoreGroupParticipantMemberId &&
            x.EffectiveDate?.Date == TanggalEfektifMember.Value.Date);

        if (existingMemberRow != null)
        {
            var memberTotalPercentage = existingMemberRow.TotalPercentage;
            if (memberTotalPercentage >= 100)
            {
                _Snackbar.ShowError("Total persentase untuk member ini sudah mencapai 100%! Tidak bisa menambah fund lagi.");
                return;
            }

            var newMemberTotal = memberTotalPercentage + _PercentageMember.Value;
            if (newMemberTotal > 100)
            {
                var maxAllowed = 100 - memberTotalPercentage;
                _Snackbar.ShowError($"Total persentase untuk member ini melebihi 100%! Maksimal yang bisa ditambahkan adalah {maxAllowed:F0}%.");
                return;
            }

            if (existingMemberRow.Funds.Any(f => f.CoreFundId == _FundReferenceForMember.CoreFundId))
            {
                _Snackbar.ShowWarning("Fund ini sudah ditambahkan untuk member ini!");
                return;
            }

            var newFund = new MemberFundDetail
            {
                FundName = _FundReferenceForMember.Name ?? string.Empty,
                Description = _FundReferenceForMember.Description ?? string.Empty,
                Currency = _FundReferenceForMember.Currency?.Value ?? string.Empty,
                Risk = _FundReferenceForMember.RiskAppetite?.Value ?? string.Empty,
                Percentage = _PercentageMember.Value,
                FundId = _FundReferenceForMember.Id,
                MvRiskAppetite = _FundReferenceForMember.RiskAppetite?.Code ?? string.Empty,
                CoreFundId = _FundReferenceForMember.CoreFundId,
                FundData = _FundReferenceForMember
            };

            existingMemberRow.Funds.Add(newFund);
        }
        else
        {
            if (_PercentageMember.Value > 100)
            {
                _Snackbar.ShowError("Persentase tidak boleh lebih dari 100%!");
                return;
            }

            var newMemberRow = new MemberFundRow
            {
                No = _MemberFundList.Count + 1,
                DocumentNo = _SelectedMemberForFund.DocumentNo ?? string.Empty,
                Name = _SelectedMemberForFund.Name ?? string.Empty,
                EffectiveDate = TanggalEfektifMember,
                CoreGroupParticipantMemberId = _SelectedMemberForFund.CoreGroupParticipantMemberId,
                MemberData = _SelectedMemberForFund,
                Funds = new List<MemberFundDetail>
                {
                    new MemberFundDetail
                    {
                        FundName = _FundReferenceForMember.Name ?? string.Empty,
                        Description = _FundReferenceForMember.Description ?? string.Empty,
                        Currency = _FundReferenceForMember.Currency?.Value ?? string.Empty,
                        Risk = _FundReferenceForMember.RiskAppetite?.Value ?? string.Empty,
                        Percentage = _PercentageMember.Value,
                        FundId = _FundReferenceForMember.Id,
                        MvRiskAppetite = _FundReferenceForMember.RiskAppetite?.Code ?? string.Empty,
                        CoreFundId = _FundReferenceForMember.CoreFundId,
                        FundData = _FundReferenceForMember
                    }
                }
            };

            _MemberFundList.Add(newMemberRow);
        }

        CalculateTotalPercentageMember();

        _FundReferenceForMember = null;
        _PercentageMember = null;
        _PercentageMemberError = string.Empty;

        if (!_IsMemberMode)
        {
            _SelectedMemberForFund = null;
            TanggalEfektifMember = DateTime.Today;
        }
        else
        {
            TanggalEfektifMember = DateTime.Today;
        }

        StateHasChanged();
    }

    private async Task EditFundMember(MemberFundRow memberRow, MemberFundDetail fundDetail)
    {
        if (!_IsMemberMode)
        {
            if (memberRow.MemberData == null && memberRow.CoreGroupParticipantMemberId.HasValue)
            {
                memberRow.MemberData = await LoadMemberDataByCoreGroupParticipantMemberId(memberRow.CoreGroupParticipantMemberId);
                
                if (memberRow.MemberData == null)
                {
                    memberRow.MemberData = new GroupParticipantMemberResponse
                    {
                        CoreGroupParticipantMemberId = memberRow.CoreGroupParticipantMemberId.Value,
                        Name = memberRow.Name ?? string.Empty,
                        DocumentNo = memberRow.DocumentNo ?? "-",
                        Nip = string.Empty
                    };
                }
            }
            
            _SelectedMemberForFund = memberRow.MemberData;
        }
        
        // Jika FundData null, coba query ulang atau buat temporary object
        if (fundDetail.FundData == null && fundDetail.CoreFundId.HasValue)
        {
            var fundListRequest = new ListRequest
            {
                Start = 1,
                Length = 1,
                Filter = new List<FilterRequest>
                {
                    new FilterRequest("corefundid", fundDetail.CoreFundId.Value.ToString())
                }
            };

            var fundRes = await _FundService.List(fundListRequest);
            if (fundRes.Succeeded && fundRes.List != null && fundRes.List.Any())
            {
                fundDetail.FundData = fundRes.List.First();
            }
            else
            {
                // Jika query masih gagal, buat temporary object dari data yang ada
                fundDetail.FundData = new FundResponse
                {
                    Id = Guid.Empty,
                    CoreFundId = fundDetail.CoreFundId.Value,
                    Name = fundDetail.FundName ?? string.Empty,
                    Description = fundDetail.Description ?? string.Empty,
                    Status = StatusApproval.Approved
                };
            }
        }
        
        TanggalEfektifMember = memberRow.EffectiveDate;
        _FundReferenceForMember = fundDetail.FundData;
        _PercentageMember = fundDetail.Percentage;
        
        _EditingMemberRow = memberRow;
        _EditingFundDetail = fundDetail;

        StateHasChanged();
    }

    private void DeleteFundMember(MemberFundRow memberRow, MemberFundDetail fundDetail)
    {
        memberRow.Funds.Remove(fundDetail);
        
        if (memberRow.Funds.Count == 0)
        {
            _MemberFundList.Remove(memberRow);
            for (int i = 0; i < _MemberFundList.Count; i++)
            {
                _MemberFundList[i].No = i + 1;
            }
        }

        CalculateTotalPercentageMember();
        StateHasChanged();
    }

    private void UpdateFundMember()
    {
        if (_EditingMemberRow == null || _EditingFundDetail == null)
            return;

        if (_FundReferenceForMember == null)
        {
            _Snackbar.ShowError("Fund harus dipilih!");
            return;
        }

        if (!_PercentageMember.HasValue || _PercentageMember.Value <= 0)
        {
            _Snackbar.ShowError("Persentase harus diisi!");
            return;
        }

        var currentTotal = _EditingMemberRow.TotalPercentage - _EditingFundDetail.Percentage;
        var newTotal = currentTotal + _PercentageMember.Value;
        if (newTotal > 100)
        {
            var maxAllowed = 100 - currentTotal;
            _Snackbar.ShowError($"Total persentase melebihi 100%! Maksimal yang bisa ditambahkan adalah {maxAllowed:F0}%.");
            return;
        }

        _EditingFundDetail.FundName = _FundReferenceForMember.Name ?? string.Empty;
        _EditingFundDetail.Description = _FundReferenceForMember.Description ?? string.Empty;
        _EditingFundDetail.Currency = _FundReferenceForMember.Currency?.Value ?? string.Empty;
        _EditingFundDetail.Risk = _FundReferenceForMember.RiskAppetite?.Value ?? string.Empty;
        _EditingFundDetail.Percentage = _PercentageMember.Value;
        _EditingFundDetail.FundId = _FundReferenceForMember.Id;
        _EditingFundDetail.MvRiskAppetite = _FundReferenceForMember.RiskAppetite?.Code ?? string.Empty;
        _EditingFundDetail.CoreFundId = _FundReferenceForMember.CoreFundId;
        _EditingFundDetail.FundData = _FundReferenceForMember;

        CalculateTotalPercentageMember();

        _EditingMemberRow = null;
        _EditingFundDetail = null;
        _FundReferenceForMember = null;
        _PercentageMember = null;
        _PercentageMemberError = string.Empty;

        if (!_IsMemberMode)
        {
            _SelectedMemberForFund = null;
            TanggalEfektifMember = DateTime.Today;
        }
        else
        {
            TanggalEfektifMember = DateTime.Today;
        }

        StateHasChanged();
    }

    private void CancelEditFundMember()
    {
        _EditingMemberRow = null;
        _EditingFundDetail = null;
        _FundReferenceForMember = null;
        _PercentageMember = null;
        _PercentageMemberError = string.Empty;
        StateHasChanged();
    }

    private void ToggleRow(MemberFundRow row)
    {
        if (_expandedRows.Contains(row))
            _expandedRows.Remove(row);
        else
            _expandedRows.Add(row);
        StateHasChanged();
    }

    private void CalculateTotalPercentageMember()
    {
        foreach (var memberRow in _MemberFundList)
        {
            memberRow.TotalPercentage = memberRow.Funds.Sum(f => f.Percentage);
        }
    }

    #endregion

    #endregion
}
