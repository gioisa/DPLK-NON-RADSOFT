namespace Radsoft.DPLK.Front.App.Client.Layout;

public partial class MainLayout : LayoutComponentBase
{
    #region Override
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await _JS.InvokeVoidAsync("eval", """
                    var loaderWrapper = document.getElementById('App-Loader-Wrapper');
                    if (loaderWrapper) {
                        loaderWrapper.remove();
                    }
                    """);
        }
        await base.OnAfterRenderAsync(firstRender);
    }
    #endregion

    #region Inject, Cascading, Parameter
    [Inject]
    private IJSRuntime _JS { get; set; }
    #endregion

    #region Field Public

    #endregion

    #region Field Element

    #endregion

    #region Field

    #endregion

    #region Method

    #endregion
}
