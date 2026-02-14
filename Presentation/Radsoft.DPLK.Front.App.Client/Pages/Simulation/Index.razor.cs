using ApexCharts;

namespace Radsoft.DPLK.Front.App.Client.Pages.Simulation;

#region Object
public class SimulationItemResponse
{
    public long Id { get; set; }
    public decimal? AdminFee { get; set; }
    public int? Age { get; set; }
    public decimal? AnnualContribution { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public decimal? EndingBalance { get; set; }
    public decimal? InitialBalance { get; set; }
    public decimal? ManagementFee { get; set; }
    public decimal? ReturnValue { get; set; }
    public long SimulationId { get; set; }
    public decimal? Total { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; }
    public bool? IsDeleted { get; set; }
}

public class SimulationRequest
{
    public decimal? AdminFeePercent { get; set; }
    public long? AgentId { get; set; }
    public decimal? AnnualGrowthContributionPercent { get; set; }
    public decimal? ContributionTotal { get; set; }
    public int? CurrentAge { get; set; }
    public decimal? EndingBalanceTotal { get; set; }
    public FrequencyContribution FrequencyContribution { get; set; }
    public decimal? InitialContribution { get; set; }
    public decimal? ManagementFeePercent { get; set; }
    public string Participant { get; set; }
    public int? PensionAge { get; set; }
    public decimal? RegularContribution { get; set; }
    public decimal? ReturnTotal { get; set; }
    public decimal? ReturnValueExpectedPercent { get; set; }
}


#endregion

public partial class Index : ComponentBase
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
    #endregion

    #region Field Element
    private MudForm _Form;
    private ApexChart<SimulationItemResponse> _Chart;
    #endregion

    #region Field
    private bool _FormIsValid;
    private SimulationRequest _SimulationRequest = new();
    private List<SimulationItemResponse> _Items = [];
    private ApexChartOptions<SimulationItemResponse> _ChartOptions = new()
    {
        Yaxis =
        [
            new YAxis
                {
                    Title = new AxisTitle
                    {
                        Text = "Saldo Akhir"
                    }
                }
        ],
        Xaxis = new XAxis
        {
            Title = new AxisTitle
            {
                Text = "Usia"
            }
        }
    };
    #endregion

    #region Method
    private async Task ResetForm()
    {
        if (!await _DialogService.Confirm())
            return;

        _SimulationRequest = new();
        _Items = [];
        StateHasChanged();

        await _Chart.UpdateSeriesAsync();
    }

    private async Task DoCalculate()
    {
        await _Form.Validate();

        if (!_FormIsValid)
        {
            _Snackbar.ShowWarning("Ada Beberapa Field Yang Belum Terisi!");
            return;
        }

        _Items = [];

        int frequency = _SimulationRequest.FrequencyContribution == FrequencyContribution.Monthly ? 12 : 1;
        decimal annualIncerementPercent = _SimulationRequest.AnnualGrowthContributionPercent.Value / 100M;
        decimal annualReturnPercent = _SimulationRequest.ReturnValueExpectedPercent.Value / 100M;
        decimal managementFeePercent = _SimulationRequest.ManagementFeePercent.Value / 100M;
        decimal adminFeePercent = _SimulationRequest.AdminFeePercent.Value / 100M;

        var ages = Enumerable.Range(_SimulationRequest.CurrentAge.Value, (_SimulationRequest.PensionAge.Value - _SimulationRequest.CurrentAge.Value) + 1);
        foreach (var item in ages)
        {
            SimulationItemResponse dataBefore = _Items.Where(a => a.Age == (item - 1)).FirstOrDefault();
            SimulationItemResponse dataCurrent = new();

            dataCurrent.Age = item;
            dataCurrent.InitialBalance = dataBefore?.EndingBalance ?? _SimulationRequest.InitialContribution;
            dataCurrent.AnnualContribution = dataBefore != null ? dataBefore.AnnualContribution * (1 + annualIncerementPercent) : (_SimulationRequest.RegularContribution * frequency);
            dataCurrent.Total = dataCurrent.InitialBalance + dataCurrent.AnnualContribution;
            dataCurrent.ReturnValue = dataCurrent.Total * annualReturnPercent;
            dataCurrent.ManagementFee = ((dataCurrent.Total + dataCurrent.ReturnValue) * managementFeePercent) * -1;
            dataCurrent.AdminFee = ((dataCurrent.Total + dataCurrent.ReturnValue) * adminFeePercent) * -1;
            dataCurrent.EndingBalance = (dataCurrent.Total + dataCurrent.ReturnValue + dataCurrent.ManagementFee + dataCurrent.AdminFee);

            _Items.Add(dataCurrent);
        }

        _SimulationRequest.ContributionTotal = _Items.Sum(a => a.AnnualContribution) + _SimulationRequest.InitialContribution;
        _SimulationRequest.EndingBalanceTotal = _Items.OrderByDescending(a => a.Age).Select(a => a.EndingBalance).FirstOrDefault();
        _SimulationRequest.ReturnTotal = _SimulationRequest.EndingBalanceTotal - _SimulationRequest.ContributionTotal;

        await _Chart.UpdateSeriesAsync();
    }


    private MarkupString SetTooltipElement(IDataPoint<SimulationItemResponse> dataPoint)
    {
        var age = (int)dataPoint.X;
        var saldoAkhir = dataPoint.Items
            .Where(a => a.Age == age)
            .Select(a => a.EndingBalance)
            .FirstOrDefault();

        string html = $"""
                <div class="border-custom p-3">
                    <table>
                        <tr>
                            <td class="fw-semibold text-muted colon-mark p-1" style="padding-right: 10px !important;">Usia</td>
                            <td class="fw-semibold p-1">{age}</td>
                        </tr>
                        <tr>
                            <td class="fw-semibold text-muted colon-mark p-1" style="padding-right: 10px !important;">Saldo Akhir</td>
                            <td class="fw-semibold p-1">Rp.{saldoAkhir?.ToCurrencyFormat(0)}</td>
                        </tr>
                    </table>
                </div>
                """;
        return new MarkupString(html);
    }
    #endregion
}
