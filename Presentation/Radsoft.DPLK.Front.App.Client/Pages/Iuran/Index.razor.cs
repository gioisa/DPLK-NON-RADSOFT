namespace Radsoft.DPLK.Front.App.Client.Pages.Iuran;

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

    #endregion

    #region Field
    private int _ActiveTabIndex = 0;
    private string _ActiveTabName = "Kode Pembayaran";
    #endregion

    #region Method
    private void ActiveTabIndexChanged(int index)
    {
        _ActiveTabIndex = index;
        _ActiveTabName = index == 0 ? "Kode Pembayaran" : "Pengajuan Iuran";
        StateHasChanged();
    }
    #endregion
}
