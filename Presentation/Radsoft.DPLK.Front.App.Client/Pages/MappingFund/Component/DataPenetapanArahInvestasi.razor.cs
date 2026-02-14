namespace Radsoft.DPLK.Front.App.Client.Pages.MappingFund.Component;

public class FundItem
{
    public int No { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Currency { get; set; }
    public string Risk { get; set; }
    public decimal Percentage { get; set; }
}

public partial class DataPenetapanArahInvestasi : ComponentBase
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
    #endregion


    #region Field
    private bool IsExpanded = true;
    private List<FundItem> _FundList = new();

    #endregion


    #region Method
    private void ToggleExpand()
    {
        IsExpanded = !IsExpanded;
        StateHasChanged();
    }
    #endregion
}
