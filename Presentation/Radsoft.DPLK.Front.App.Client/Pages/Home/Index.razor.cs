namespace Radsoft.DPLK.Front.App.Client.Pages.Home;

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
            _ = GetInformasiFundInvestment();
            _ = GetNews();
        }

        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private ISnackbar _Snackbar { get; set; }
    [Inject]
    private ITokenService _TokenService { get; set; }
    [Inject]
    private IPortfolioService _PortfolioService { get; set; }
    [Inject]
    private INewsService _NewsService { get; set; }
    #endregion

    #region Field Element
    private ApexCharts.ApexChart<FundInvestmentChart> _FundInvestmentChart;
    #endregion

    #region Field
    private LoggedUserInfoModel _LoggedUser = null;

    private DateTime? _NabDate = null;
    private decimal _TotalMarketValue = 0M;
    private decimal _TotalAmount = 0M;
    private decimal _TotalUnit = 0M;
    private decimal _TotalUnrealized = 0M;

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

    private bool _FundInvestmentChartIsLoading;

    private List<NewsResponse> _News = [];
    private bool _NewsIsLoading;
    #endregion

    #region Method
    private async Task GetInformasiFundInvestment()
    {
        _FundInvestmentChartIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new GetPortfolioInformasiFundInvestmentRequest
            {
                ParticipantType = _LoggedUser.ParticipantType,
                Date = DateTime.Now,
                IsPic = true
            };

            if (_LoggedUser.ParticipantType == ParticipantType.Individu)
                req.Id = _LoggedUser.CoreParticipantId;

            if (_LoggedUser.ParticipantType == ParticipantType.Group)
                req.Id = _LoggedUser.CoreGroupParticipantId;

            var res = await _PortfolioService.GetPortfolioInformasiFundInvestment(req);
            if (res.Succeeded)
            {
                _NabDate = res.List.Select(a => a.Date.ToDateTime(TimeOnly.MinValue)).FirstOrDefault();

                _TotalMarketValue = res.List.Sum(a => a.TotalMarketValue);
                _TotalAmount = res.List.Sum(a => a.TotalAmount);
                _TotalUnit = res.List.Sum(a => a.TotalUnit);
                _TotalUnrealized = res.List.Sum(a => a.TotalUnrealized);

                _FundInvestmentDataChart = [.. res.List.Select(a => new FundInvestmentChart
                {
                    Fund = a.Fund ?? "-",
                    Value = a.TotalMarketValue
                })];
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetInformasiPemilikRekening :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetInformasiFundInvestment :: {ex.Message}");
        }

        _FundInvestmentChartIsLoading = false;
        StateHasChanged();

        if (_FundInvestmentChart is not null)
            await _FundInvestmentChart.RenderAsync();
    }


    private async Task GetNews()
    {
        _NewsIsLoading = true;
        StateHasChanged();

        try
        {
            var req = new ListRequest
            {
                Start = 1,
                Length = 10,
                Filter =
                [
                    new FilterRequest("not_expired", "")
                ],
                Sort = new SortRequest("createdat", SortTypeEnum.DESC)
            };

            var res = await _NewsService.List(req);
            if (res.Succeeded)
            {
                _News = res.List;
            }
            else
                _Snackbar.ShowError($"Something went wrong while request at GetNews :: {res.GetErrorMessage()}");
        }
        catch (Exception ex)
        {
            _Snackbar.ShowError($"Something went wrong at GetNews :: {ex.Message}");
        }

        _NewsIsLoading = false;
        StateHasChanged();
    }
    #endregion
}
