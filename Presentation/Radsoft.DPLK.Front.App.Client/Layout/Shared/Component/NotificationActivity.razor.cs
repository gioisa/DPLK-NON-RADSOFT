namespace Radsoft.DPLK.Front.App.Client.Layout.Shared.Component;

public partial class NotificationActivity : ComponentBase
{
    #region Parameter
    [Parameter]
    public string Image { get; set; }
    [Parameter]
    public int? ImageWidth { get; set; }
    [Parameter]
    public int? ImageHeight { get; set; }
    [Parameter]
    public string Subject { get; set; }
    [Parameter]
    public string Description { get; set; }
    [Parameter]
    public RenderFragment ChildContent { get; set; }
    #endregion
}
