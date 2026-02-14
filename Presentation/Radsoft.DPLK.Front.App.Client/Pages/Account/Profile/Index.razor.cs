
namespace Radsoft.DPLK.Front.App.Client.Pages.Account.Profile;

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
    [CascadingParameter]
    public MainContent _MainContent { get; set; }
    #endregion

    #region Field Public
    public bool FormMode { get; set; } = false;
    #endregion

    #region Field

    #endregion

    #region Method
    public void SetFormMode(bool value)
    {
        FormMode = value;
        StateHasChanged();
    }
    #endregion
}
