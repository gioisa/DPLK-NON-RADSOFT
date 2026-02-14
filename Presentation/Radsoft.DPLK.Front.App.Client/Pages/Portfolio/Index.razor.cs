namespace Radsoft.DPLK.Front.App.Client.Pages.Portfolio;

public class FundInvestmentChart
{
    public string Fund { get; set; }
    public decimal Value { get; set; }
}

public partial class Index : ComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _LoggedUser = await _TokenService.GetUserInfo();
            StateHasChanged();
            _ = GetHeaderInfo();
            GetAll();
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
    private IJSRuntime _JS { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IProductService _ProductService { get; set; }
    [Inject]
    private IParticipantService _ParticipantService { get; set; }
    [Inject]
    private IGroupParticipantService _GroupParticipantService { get; set; }
    [Inject]
    private IPortfolioService _PortfolioService { get; set; }
    [Inject]
    private IFundPositionService _FundPositionService { get; set; }
    [CascadingParameter]
    private MainContent _MainContent { get; set; }
    #endregion

    #region Field Element
    private ApexCharts.ApexChart<FundInvestmentChart> _FundInvestmentChart;
    private MudDataGrid<TableRowWrapper<FundPositionResponse>> _Table;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;

    private ProductResponse _FilterProductSelectedItem = null;
    private GroupParticipantMemberResponse _MemberSelected = null;

    private bool _HeaderInfoIsLoading;
    private string _Name = "-";
    private string _DateOfBirth = "-";
    private string _Id = "-";
    private string _IdLabel = "NIP";
    private string _DocumenNo = "-";

    private string _CompanyName = "-";
    private string _CompanyAddress = "-";

    private List<FundInvestmentChart> _FundInvestmentDataChart = [];
    private ApexCharts.ApexChartOptions<FundInvestmentChart> _FundInvestmentChartOptions = new ApexCharts.ApexChartOptions<FundInvestmentChart>
    {
        Legend = new ApexCharts.Legend
        {
            Position = ApexCharts.LegendPosition.Bottom,
            HorizontalAlign = ApexCharts.Align.Center,
            FontSize = "18px"
        }
    };

    private bool _ListInformasiPemilikRekeningIsLoading;
    private List<GetPortfolioInformasiRekeningResponse> _ListInformasiPemilikRekening = [];

    private bool _ListInformasiFundInvestmentIsLoading;
    private List<GetPortfolioInformasiFundInvestmentResponse> _ListInformasiFundInvestment = [];

    private bool _TableIsLoading;
    #endregion

    #region Method
    private string SectionTitle()
    {
        string result = "- ";
        if (_LoggedUser == null)
            return result;

        if (_LoggedUser.ParticipantType == ParticipantType.Individu)
            return (result + "Individu");

        if (_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
            return (result + "Instansi");

        if (_LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic)
            return (result + "Member");

        return result;
    }

    private async Task GetHeaderInfo()
    {
        _IdLabel = "NIP";
        _HeaderInfoIsLoading = true;
        StateHasChanged();

        if (_LoggedUser.ParticipantType == ParticipantType.Individu)
        {
            var res = await _ParticipantService.GetMiniInfo(_LoggedUser.CoreParticipantId);

            _Name = res.Data?.Name ?? "-";
            _DateOfBirth = res.Data?.DateOfBirth?.ToString("dd MMMM yyyy") ?? "-";
            _Id = res.Data?.IdCardNumber ?? "-";
            _IdLabel = "No KTP";
            _DocumenNo = res.Data?.DocumentNo ?? "-";
        }
        else if (_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
        {
            var res = await _GroupParticipantService.GetMiniInfo(_LoggedUser.CoreGroupParticipantId);

            _CompanyName = res.Data?.Name ?? "-";
            _CompanyAddress = res.Data?.Address ?? "-";
        }
        else if (_LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic)
        {
            var res = await _GroupParticipantService.MemberGetMiniInfo(_LoggedUser.CoreGroupParticipantId, _LoggedUser.CoreGroupParticipantMemberId);

            _Name = res.Data?.Name ?? "-";
            _DateOfBirth = res.Data?.DateOfBirth?.ToString("dd MMMM yyyy") ?? "-";
            _Id = res.Data?.Nip ?? "-";
            _DocumenNo = res.Data?.DocumentNo ?? "-";
            _CompanyName = res.Data?.CompanyName ?? "-";
            _CompanyAddress = res.Data?.CompanyAddress ?? "-";
        }

        _HeaderInfoIsLoading = false;
        StateHasChanged();
    }

    private void ResetHeaderInfo()
    {
        _Name = "-";
        _DateOfBirth = "-";
        _Id = "-";
        _IdLabel = "NIP";
        _DocumenNo = "-";
        StateHasChanged();
    }

    private async Task<IEnumerable<ProductResponse>> SearchProduct(string value)
    {
        List<ProductResponse> result = [];
        try
        {
            var req = new ListRequest
            {
                Start = 1,
                Length = 11,
                Filter = [new("status", StatusApproval.Approved.ToString())],
                Sort = new("name", SortTypeEnum.ASC)
            };

            if (_LoggedUser != null)
                req.Filter.Add(new("participanttype2", _LoggedUser.ParticipantType.ToString()));

            if (!string.IsNullOrEmpty(value))
                req.Filter.Add(new("search", value));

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

    private void ProductChanged(ProductResponse value)
    {
        _FilterProductSelectedItem = value;
        StateHasChanged();
        GetAll();
    }

    private async Task Download()
    {
        _MainContent.ShowLoading(true);

        try
        {
            var req = new GetPortfolioReportRequest
            {
                ProductId = _FilterProductSelectedItem?.CoreId ?? null,
                ParticipantType = _LoggedUser.ParticipantType,
                IsPic = _LoggedUser.IsPic,
                Date = DateTime.Now
            };

            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
                req.Id = _LoggedUser.CoreParticipantId;

            if (_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
            {
                req.Id = _LoggedUser.CoreGroupParticipantId;

                if (_MemberSelected is not null)
                {
                    req.Id = _MemberSelected.CoreGroupParticipantMemberId ?? 0;
                    req.IsPic = false;
                }
            }

            if (_LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic)
                req.Id = _LoggedUser.CoreGroupParticipantMemberId;

            var res = await _PortfolioService.ReportPdf(req);
            if (res.Succeeded)
                _ = _JS.DownloadFile(res.Data.Filename, res.Data.MimeType, res.Data.Base64);
            else
                _Snackbar.ShowError($"Something went wrong while request at Download Report :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at Download Report :: {ex.Message}");
        }

        _MainContent.ShowLoading(false);
    }

    private async Task ShowDialogReferenceMember()
    {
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
            OnClearReferenceMember();

            _MemberSelected = dialogResult.Data as GroupParticipantMemberResponse;

            _Name = _MemberSelected?.Name ?? "-";
            _DateOfBirth = _MemberSelected?.DateOfBirth?.ToString("dd MMMM yyyy") ?? "-";
            _Id = _MemberSelected?.Nip ?? "-";
            _DocumenNo = _MemberSelected?.DocumentNo ?? "-";

            StateHasChanged();

            GetAll();
        }
    }

    private void OnClearReferenceMember()
    {
        _MemberSelected = null;
        StateHasChanged();
        ResetHeaderInfo();
    }

    private void GetAll()
    {
        _ = GetInformasiPemilikRekening();
        _ = GetInformasiFundInvestment();
        _ = _Table.ReloadServerData();
    }

    private async Task GetInformasiPemilikRekening()
    {
        _ListInformasiPemilikRekeningIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new GetPortfolioInformasiRekeningRequest
            {
                CoreProductId = _FilterProductSelectedItem?.CoreId ?? null,
                ParticipantType = _LoggedUser.ParticipantType,
                IsPic = _LoggedUser.IsPic,
                Date = DateTime.Now
            };

            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
                req.Id = _LoggedUser.CoreParticipantId;

            if(_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
            {
                req.Id = _LoggedUser.CoreGroupParticipantId;

                if (_MemberSelected is not null)
                {
                    req.Id = _MemberSelected.CoreGroupParticipantMemberId ?? 0;
                    req.IsPic = false;
                }
            }

            if (_LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic)
                req.Id = _LoggedUser.CoreGroupParticipantMemberId;

            var res = await _PortfolioService.GetPortfolioInformasiRekening(req);
            if (res.Succeeded)
            {
                var total = res.List.Sum(a => a.Total);

                res.List.ForEach(a =>
                {
                    a.KepemilikanPersen = total == 0 ? 0 : a.Total / total;
                });

                _ListInformasiPemilikRekening = res.List;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetInformasiPemilikRekening :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetInformasiPemilikRekening :: {ex.Message}");
        }
        
        _ListInformasiPemilikRekeningIsLoading = false;
        StateHasChanged();
    }

    private async Task GetInformasiFundInvestment()
    {
        _ListInformasiFundInvestmentIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new GetPortfolioInformasiFundInvestmentRequest
            {
                CoreProductId = _FilterProductSelectedItem?.CoreId ?? null,
                ParticipantType = _LoggedUser.ParticipantType,
                IsPic = _LoggedUser.IsPic,
                Date = DateTime.Now
            };

            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
                req.Id = _LoggedUser.CoreParticipantId;

            if (_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
            {
                req.Id = _LoggedUser.CoreGroupParticipantId;

                if (_MemberSelected is not null)
                {
                    req.Id = _MemberSelected.CoreGroupParticipantMemberId ?? 0;
                    req.IsPic = false;
                }
            }

            if (_LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic)
                req.Id = _LoggedUser.CoreGroupParticipantMemberId;

            var res = await _PortfolioService.GetPortfolioInformasiFundInvestment(req);
            if (res.Succeeded)
            {
                _FundInvestmentDataChart = [.. res.List.Select(a => new FundInvestmentChart
                {
                    Fund = a.Fund ?? "-",
                    Value = a.TotalMarketValue
                })];

                var total = res.List.Sum(a => a.TotalMarketValue);

                res.List.ForEach(a =>
                {
                    a.KepemilikanPersen = total == 0 ? 0 : a.TotalMarketValue / total;
                });

                _ListInformasiFundInvestment = res.List;

            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetInformasiPemilikRekening :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetInformasiFundInvestment :: {ex.Message}");
        }

        _ListInformasiFundInvestmentIsLoading = false;
        StateHasChanged();

        if (_FundInvestmentChart is not null)
            await _FundInvestmentChart.RenderAsync();
    }

    private async Task<GridData<TableRowWrapper<FundPositionResponse>>> GetDataTable(GridState<TableRowWrapper<FundPositionResponse>> state)
    {
        var result = new GridData<TableRowWrapper<FundPositionResponse>>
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
            var param = new ListRequest
            {
                Start = state.Page + 1,
                Length = state.PageSize,
                Filter =
                [
                    new("participanttype", $"{_LoggedUser.ParticipantType}"),
                    new("status", StatusApproval.Approved.ToString())
                ],
                Sort = state.SortDefinitions.GetColumnSort("createdat", SortTypeEnum.DESC)
            };

            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
            {
                param.Filter.Add(new("additional_filter", "by_max_date"));
                param.Filter.Add(new("coreparticipantid", $"{_LoggedUser.CoreParticipantId}"));
            }

            if (_LoggedUser.ParticipantType == ParticipantType.Group && _LoggedUser.IsPic)
            {
                param.Filter.Add(new("additional_filter", "by_max_date_&&_group_participant_id"));
                param.Filter.Add(new("additional_value_core_group_participant_id", $"{_LoggedUser.CoreGroupParticipantId}"));

                if (_MemberSelected is not null)
                    param.Filter.Add(new("coreparticipantid", $"{_MemberSelected.CoreGroupParticipantMemberId}"));
            }

            if (_LoggedUser.ParticipantType == ParticipantType.Group && !_LoggedUser.IsPic)
            {
                param.Filter.Add(new("additional_filter", "by_max_date_&&_group_participant_id"));
                param.Filter.Add(new("additional_value_core_group_participant_id", $"{_LoggedUser.CoreGroupParticipantId}"));
                param.Filter.Add(new("coreparticipantid", $"{_LoggedUser.CoreGroupParticipantMemberId}"));
            }

            if (_FilterProductSelectedItem is not null)
                param.Filter.Add(new("coreproductid", $"{_FilterProductSelectedItem.CoreId}"));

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
    #endregion
}
