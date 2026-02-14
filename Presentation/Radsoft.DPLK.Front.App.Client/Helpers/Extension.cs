namespace Radsoft.DPLK.Front.App.Client.Helpers;

#region MudBlazor
public static class MudBlazorExtension
{
    private enum TypeDialogMessageBox
    {
        Success,
        Info,
        Warning,
        Error
    }

    #region Snackbar
    public static void Show(this ISnackbar snackbar, string message, Action<SnackbarOptions> configure = null)
    {
        snackbar.Show(message, Severity.Normal, configure);
    }

    public static void ShowSuccess(this ISnackbar snackbar, string message, Action<SnackbarOptions> configure = null)
    {
        snackbar.Show(message, Severity.Success, configure);
    }

    public static void ShowInfo(this ISnackbar snackbar, string message, Action<SnackbarOptions> configure = null)
    {
        snackbar.Show(message, Severity.Info, configure);
    }

    public static void ShowWarning(this ISnackbar snackbar, string message, Action<SnackbarOptions> configure = null)
    {
        snackbar.Show(message, Severity.Warning, configure);
    }

    public static void ShowError(this ISnackbar snackbar, string message, Action<SnackbarOptions> configure = null)
    {
        snackbar.Show(message, Severity.Error, configure);
    }

    private static void Show(this ISnackbar snackbar, string message, Severity severity, Action<SnackbarOptions> configure = null)
    {
        snackbar.Clear();
        snackbar.Add(message, severity, configure);
    }
    #endregion

    #region Dialog
    public static async Task<bool> Confirm(this IDialogService dialogService, string title = "Konfirmasi", string message = "Apakah Anda Yakin?")
    {
        var html = new MarkupString($@"
                <div class=""d-flex flex-md-row flex-column gap-4 align-center"">
                    <div class=""d-flex justify-center align-start"">
                        <i class=""ri-question-line"" style=""font-size: 4rem;background: #C1F2C9;border-radius: 50%;color: #08C12C;""></i>
                    </div>
                    <div>
                        <p class=""fw-bold mb-1"">{title}</p>
                        <p class=""mb-0"">{message}</p>
                    </div>
                </div>
            ");

        var confirm = await dialogService.ShowMessageBox("", html, yesText: "Ya", noText: "Tidak", options: DialogWidth.XS);
        if (confirm == null || !confirm.Value)
            return false;
        return true;
    }

    public static async Task ShowSuccess(this IDialogService dialogService, string title = "Perhatian", string message = "")
    {
        await dialogService.ShowMessageBox(TypeDialogMessageBox.Success, title, message);
    }

    public static async Task ShowInfo(this IDialogService dialogService, string title = "Perhatian", string message = "")
    {
        await dialogService.ShowMessageBox(TypeDialogMessageBox.Info, title, message);
    }

    public static async Task ShowWarning(this IDialogService dialogService, string title = "Perhatian", string message = "")
    {
        await dialogService.ShowMessageBox(TypeDialogMessageBox.Warning, title, message);
    }

    public static async Task ShowError(this IDialogService dialogService, string title = "Perhatian", string message = "")
    {
        await dialogService.ShowMessageBox(TypeDialogMessageBox.Error, title, message);
    }

    private static async Task ShowMessageBox(this IDialogService dialogService, TypeDialogMessageBox type, string title, string message)
    {
        var bgColor = string.Empty;
        var color = string.Empty;
        var icon = string.Empty;
        switch (type)
        {
            case TypeDialogMessageBox.Success:
                bgColor = "#C1F2C9";
                color = "#08C12C";
                icon = "ri-check-double-line";
                break;

            case TypeDialogMessageBox.Info:
                bgColor = "#dad7fb";
                color = "#647bf9";
                icon = "ri-information-line";
                break;

            case TypeDialogMessageBox.Warning:
                bgColor = "#fff4ca";
                color = "#d0d239";
                icon = "ri-error-warning-line";
                break;

            case TypeDialogMessageBox.Error:
                bgColor = "#ffcaca";
                color = "#f2522a";
                icon = "ri-error-warning-line";
                break;
        }

        var html = new MarkupString($@"
                <div class=""d-flex flex-md-row flex-column gap-4 p-3 pt-0"">
                    <div class=""d-flex justify-center align-start"">
                        <i class=""{icon}"" style=""font-size: 4rem;background: {bgColor};border-radius: 50%;color: {color};""></i>
                    </div>
                    <div>
                        <div class=""fw-bold mb-1"">{title}</div>
                        <div>{message}</div>
                    </div>
                </div>
            ");

        await dialogService.ShowMessageBox("", html, yesText: null, options: DialogWidth.SM);
    }
    #endregion

    public static SortRequest GetColumnSort<T>(this ICollection<SortDefinition<TableRowWrapper<T>>> sortDefinitions, string defaultColumnSort, SortTypeEnum sortTypeEnum, Dictionary<string, string> aliasColumn = null)
    {
        SortRequest result = new(defaultColumnSort, sortTypeEnum);
        try
        {
            if (sortDefinitions.Count == 0)
                return result;

            var obj = sortDefinitions.FirstOrDefault();
            var column = obj.SortBy.Replace("Data.", "");
            if (Guid.TryParse(column, out _))
                column = obj.SortFunc(null!)?.ToString() ?? string.Empty;
            if (aliasColumn is not null && aliasColumn.TryGetValue(column, out string _column))
                column = _column;

            return new(column, obj.Descending ? SortTypeEnum.DESC : SortTypeEnum.ASC);
        }
        catch
        {
            return result;
        }
    }
}

public static class DialogWidth
{
    public static DialogOptions XS { get; set; } = new() { MaxWidth = MaxWidth.ExtraSmall };
    public static DialogOptions SM { get; set; } = new() { MaxWidth = MaxWidth.Small };
    public static DialogOptions MD { get; set; } = new() { MaxWidth = MaxWidth.Medium };
    public static DialogOptions LG { get; set; } = new() { MaxWidth = MaxWidth.Large };
    public static DialogOptions XL { get; set; } = new() { MaxWidth = MaxWidth.ExtraLarge };
    public static DialogOptions XXL { get; set; } = new() { MaxWidth = MaxWidth.ExtraExtraLarge };
    public static DialogOptions FullScreen { get; set; } = new() { FullScreen = true };
}
#endregion

#region JS Runtime
public static class JSRuntimeExtensionMethods
{
    public static async ValueTask InitializeLogOffTimer<T>(this IJSRuntime js, DotNetObjectReference<T> dotNetObjectReference, int minute) where T : class
    {
        await js.InvokeVoidAsync("InitializeLogOffTimer", dotNetObjectReference, minute);
    }

    public static async ValueTask DownloadFile(this IJSRuntime js, string filename, string mimeType, string base64String)
    {
        await js.InvokeVoidAsync("Base64ToFile", filename, mimeType, base64String);
    }

    public static async ValueTask PreviewFile(this IJSRuntime js, string filename, string mimeType, string base64String)
    {
        await js.InvokeVoidAsync("PreviewFile", filename, mimeType, base64String);
    }

    public static async ValueTask<string> GetObjectUrl(this IJSRuntime js, string mimeType, string base64String)
    {
        return await js.InvokeAsync<string>("GetObjectUrl", mimeType, base64String);
    }
}
#endregion

#region Remix Icon
// https://remixicon.com/
public static class IconsExtension
{
    public const string FlowChart = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M6 21.5C4.067 21.5 2.5 19.933 2.5 18C2.5 16.067 4.067 14.5 6 14.5C7.5852 14.5 8.92427 15.5538 9.35481 16.9991L15 16.9993V15L17 14.9993V9.24332L14.757 6.99932H9V8.99996H3V2.99996H9V4.99932H14.757L18 1.75732L22.2426 5.99996L19 9.24132V14.9993L21 15V21H15V18.9993L9.35499 19.0002C8.92464 20.4458 7.58543 21.5 6 21.5ZM6 16.5C5.17157 16.5 4.5 17.1715 4.5 18C4.5 18.8284 5.17157 19.5 6 19.5C6.82843 19.5 7.5 18.8284 7.5 18C7.5 17.1715 6.82843 16.5 6 16.5ZM19 17H17V19H19V17ZM18 4.58575L16.5858 5.99996L18 7.41418L19.4142 5.99996L18 4.58575ZM7 4.99996H5V6.99996H7V4.99996Z\"></path></svg>";
    public const string UserLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M4 22C4 17.5817 7.58172 14 12 14C16.4183 14 20 17.5817 20 22H18C18 18.6863 15.3137 16 12 16C8.68629 16 6 18.6863 6 22H4ZM12 13C8.685 13 6 10.315 6 7C6 3.685 8.685 1 12 1C15.315 1 18 3.685 18 7C18 10.315 15.315 13 12 13ZM12 11C14.21 11 16 9.21 16 7C16 4.79 14.21 3 12 3C9.79 3 8 4.79 8 7C8 9.21 9.79 11 12 11Z\"></path></svg>";
    public const string ContactsBook2Line = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M20 22H6C4.34315 22 3 20.6569 3 19V5C3 3.34315 4.34315 2 6 2H20C20.5523 2 21 2.44772 21 3V21C21 21.5523 20.5523 22 20 22ZM19 20V18H6C5.44772 18 5 18.4477 5 19C5 19.5523 5.44772 20 6 20H19ZM5 16.1707C5.31278 16.0602 5.64936 16 6 16H19V4H6C5.44772 4 5 4.44772 5 5V16.1707ZM12 10C10.8954 10 10 9.10457 10 8C10 6.89543 10.8954 6 12 6C13.1046 6 14 6.89543 14 8C14 9.10457 13.1046 10 12 10ZM9 14C9 12.3431 10.3431 11 12 11C13.6569 11 15 12.3431 15 14H9Z\"></path></svg>";
    public const string ContactsBookUploadLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M19.0049 2C20.1068 2 21 2.89821 21 3.9908V20.0092C21 21.1087 20.1074 22 19.0049 22H3V2H19.0049ZM7 4H5V20H7V4ZM19 4H9V20H19V4ZM14 8L18 12H15V16H13V12H10L14 8ZM24 12V16H22V12H24ZM24 6V10H22V6H24Z\"></path></svg>";
    public const string Building4Line = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M21 20H23V22H1V20H3V3C3 2.44772 3.44772 2 4 2H20C20.5523 2 21 2.44772 21 3V20ZM19 20V4H5V20H19ZM8 11H11V13H8V11ZM8 7H11V9H8V7ZM8 15H11V17H8V15ZM13 15H16V17H13V15ZM13 11H16V13H13V11ZM13 7H16V9H13V7Z\"></path></svg>";
    public const string CalendarTodoLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M9 1V3H15V1H17V3H21C21.5523 3 22 3.44772 22 4V20C22 20.5523 21.5523 21 21 21H3C2.44772 21 2 20.5523 2 20V4C2 3.44772 2.44772 3 3 3H7V1H9ZM20 11H4V19H20V11ZM8 14V16H6V14H8ZM18 14V16H10V14H18ZM7 5H4V9H20V5H17V7H15V5H9V7H7V5Z\"></path></svg>";
    public const string HandCoinLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M5.00488 9.00293C5.55717 9.00293 6.00488 9.45064 6.00488 10.0029C7.63965 10.0029 9.14352 10.5633 10.3349 11.5025L12.5049 11.5029C13.8375 11.5029 15.0348 12.0822 15.8588 13.0027L19.0049 13.0029C20.9972 13.0029 22.7173 14.1682 23.521 15.8543C21.1562 18.975 17.3268 21.0029 13.0049 21.0029C10.2142 21.0029 7.85466 20.3997 5.944 19.345C5.80557 19.7285 5.43727 20.0029 5.00488 20.0029H2.00488C1.4526 20.0029 1.00488 19.5552 1.00488 19.0029V10.0029C1.00488 9.45064 1.4526 9.00293 2.00488 9.00293H5.00488ZM6.00589 12.0029L6.00488 17.0249L6.05024 17.0574C7.84406 18.3178 10.183 19.0029 13.0049 19.0029C16.0089 19.0029 18.8035 17.8473 20.84 15.8735L20.9729 15.7399L20.8537 15.6395C20.3897 15.2765 19.8205 15.0513 19.2099 15.0099L19.0049 15.0029L16.8934 15.003C16.9664 15.3246 17.0049 15.6593 17.0049 16.0029V17.0029H8.00488V15.0029L14.7949 15.0019L14.7605 14.9235C14.38 14.1299 13.593 13.5682 12.6693 13.5082L12.5049 13.5029L9.57547 13.5028C8.66823 12.5774 7.40412 12.0032 6.00589 12.0029ZM4.00488 11.0029H3.00488V18.0029H4.00488V11.0029ZM18.0049 5.00293C19.6617 5.00293 21.0049 6.34608 21.0049 8.00293C21.0049 9.65978 19.6617 11.0029 18.0049 11.0029C16.348 11.0029 15.0049 9.65978 15.0049 8.00293C15.0049 6.34608 16.348 5.00293 18.0049 5.00293ZM18.0049 7.00293C17.4526 7.00293 17.0049 7.45064 17.0049 8.00293C17.0049 8.55521 17.4526 9.00293 18.0049 9.00293C18.5572 9.00293 19.0049 8.55521 19.0049 8.00293C19.0049 7.45064 18.5572 7.00293 18.0049 7.00293ZM11.0049 2.00293C12.6617 2.00293 14.0049 3.34608 14.0049 5.00293C14.0049 6.65978 12.6617 8.00293 11.0049 8.00293C9.34803 8.00293 8.00488 6.65978 8.00488 5.00293C8.00488 3.34608 9.34803 2.00293 11.0049 2.00293ZM11.0049 4.00293C10.4526 4.00293 10.0049 4.45064 10.0049 5.00293C10.0049 5.55521 10.4526 6.00293 11.0049 6.00293C11.5572 6.00293 12.0049 5.55521 12.0049 5.00293C12.0049 4.45064 11.5572 4.00293 11.0049 4.00293Z\"></path></svg>";
    public const string SwapBoxLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M4.00488 5.00293V19.0029H20.0049V5.00293H4.00488ZM3.00488 3.00293H21.0049C21.5572 3.00293 22.0049 3.45064 22.0049 4.00293V20.0029C22.0049 20.5552 21.5572 21.0029 21.0049 21.0029H3.00488C2.4526 21.0029 2.00488 20.5552 2.00488 20.0029V4.00293C2.00488 3.45064 2.4526 3.00293 3.00488 3.00293ZM15.0049 7.00293L18.5049 10.0029L15.0049 13.0029V11.0029H11.0049V9.00293H15.0049V7.00293ZM9.00488 17.0029L5.50488 14.0029L9.00488 11.0029V13.0029H13.0049V15.0029H9.00488V17.0029Z\"></path></svg>";
    public const string Upload2Line = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M4 19H20V12H22V20C22 20.5523 21.5523 21 21 21H3C2.44772 21 2 20.5523 2 20V12H4V19ZM13 9V16H11V9H6L12 3L18 9H13Z\"></path></svg>";
    public const string FileCopy2Line = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M6.9998 6V3C6.9998 2.44772 7.44752 2 7.9998 2H19.9998C20.5521 2 20.9998 2.44772 20.9998 3V17C20.9998 17.5523 20.5521 18 19.9998 18H16.9998V20.9991C16.9998 21.5519 16.5499 22 15.993 22H4.00666C3.45059 22 3 21.5554 3 20.9991L3.0026 7.00087C3.0027 6.44811 3.45264 6 4.00942 6H6.9998ZM5.00242 8L5.00019 20H14.9998V8H5.00242ZM8.9998 6H16.9998V16H18.9998V4H8.9998V6ZM7 11H13V13H7V11ZM7 15H13V17H7V15Z\"></path></svg>";
    public const string FileCopy = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M6.9998 6V3C6.9998 2.44772 7.44752 2 7.9998 2H19.9998C20.5521 2 20.9998 2.44772 20.9998 3V17C20.9998 17.5523 20.5521 18 19.9998 18H16.9998V20.9991C16.9998 21.5519 16.5499 22 15.993 22H4.00666C3.45059 22 3 21.5554 3 20.9991L3.0026 7.00087C3.0027 6.44811 3.45264 6 4.00942 6H6.9998ZM5.00242 8L5.00019 20H14.9998V8H5.00242ZM8.9998 6H16.9998V16H18.9998V4H8.9998V6Z\"></path></svg>";
    public const string FilePdf = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M5 4H15V8H19V20H5V4ZM3.9985 2C3.44749 2 3 2.44405 3 2.9918V21.0082C3 21.5447 3.44476 22 3.9934 22H20.0066C20.5551 22 21 21.5489 21 20.9925L20.9997 7L16 2H3.9985ZM10.4999 7.5C10.4999 9.07749 10.0442 10.9373 9.27493 12.6534C8.50287 14.3757 7.46143 15.8502 6.37524 16.7191L7.55464 18.3321C10.4821 16.3804 13.7233 15.0421 16.8585 15.49L17.3162 13.5513C14.6435 12.6604 12.4999 9.98994 12.4999 7.5H10.4999ZM11.0999 13.4716C11.3673 12.8752 11.6042 12.2563 11.8037 11.6285C12.2753 12.3531 12.8553 13.0182 13.5101 13.5953C12.5283 13.7711 11.5665 14.0596 10.6352 14.4276C10.7999 14.1143 10.9551 13.7948 11.0999 13.4716Z\"></path></svg>";
    public const string CheckDoubleLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M11.602 13.7599L13.014 15.1719L21.4795 6.7063L22.8938 8.12051L13.014 18.0003L6.65 11.6363L8.06421 10.2221L10.189 12.3469L11.6025 13.7594L11.602 13.7599ZM11.6037 10.9322L16.5563 5.97949L17.9666 7.38977L13.014 12.3424L11.6037 10.9322ZM8.77698 16.5873L7.36396 18.0003L1 11.6363L2.41421 10.2221L3.82723 11.6352L3.82604 11.6363L8.77698 16.5873Z\"></path></svg>";
    public const string FileExcelLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M13.2 12L16 16H13.6L12 13.7143L10.4 16H8L10.8 12L8 8H10.4L12 10.2857L13.6 8H15V4H5V20H19V8H16L13.2 12ZM3 2.9918C3 2.44405 3.44749 2 3.9985 2H16L20.9997 7L21 20.9925C21 21.5489 20.5551 22 20.0066 22H3.9934C3.44476 22 3 21.5447 3 21.0082V2.9918Z\"></path></svg>";
    public const string FileUpload = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M15 4H5V20H19V8H15V4ZM3 2.9918C3 2.44405 3.44749 2 3.9985 2H16L20.9997 7L21 20.9925C21 21.5489 20.5551 22 20.0066 22H3.9934C3.44476 22 3 21.5447 3 21.0082V2.9918ZM13 12V16H11V12H8L12 8L16 12H13Z\"></path></svg>";
    public const string File = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M9 2.00318V2H19.9978C20.5513 2 21 2.45531 21 2.9918V21.0082C21 21.556 20.5551 22 20.0066 22H3.9934C3.44476 22 3 21.5501 3 20.9932V8L9 2.00318ZM5.82918 8H9V4.83086L5.82918 8ZM11 4V9C11 9.55228 10.5523 10 10 10H5V20H19V4H11Z\"></path></svg>";
    public const string QuestionMark = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path d=\"M12 22C6.47715 22 2 17.5228 2 12C2 6.47715 6.47715 2 12 2C17.5228 2 22 6.47715 22 12C22 17.5228 17.5228 22 12 22ZM12 20C16.4183 20 20 16.4183 20 12C20 7.58172 16.4183 4 12 4C7.58172 4 4 7.58172 4 12C4 16.4183 7.58172 20 12 20ZM11 15H13V17H11V15ZM13 13.3551V14H11V12.5C11 11.9477 11.4477 11.5 12 11.5C12.8284 11.5 13.5 10.8284 13.5 10C13.5 9.17157 12.8284 8.5 12 8.5C11.2723 8.5 10.6656 9.01823 10.5288 9.70577L8.56731 9.31346C8.88637 7.70919 10.302 6.5 12 6.5C13.933 6.5 15.5 8.067 15.5 10C15.5 11.5855 14.4457 12.9248 13 13.3551Z\"></path></svg>";
    public const string Download2Line = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path fill=\"none\" d=\"M0 0h24v24H0z\"></path><path d=\"M13 10H18L12 16L6 10H11V3H13V10ZM4 19H20V12H22V20C22 20.5523 21.5523 21 21 21H3C2.44772 21 2 20.5523 2 20V12H4V19Z\"></path></svg>";
    public const string FileDownloadLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path fill=\"none\" d=\"M0 0h24v24H0z\"></path><path d=\"M13 12H16L12 16L8 12H11V8H13V12ZM15 4H5V20H19V8H15V4ZM3 2.9918C3 2.44405 3.44749 2 3.9985 2H16L20.9997 7L21 20.9925C21 21.5489 20.5551 22 20.0066 22H3.9934C3.44476 22 3 21.5447 3 21.0082V2.9918Z\"></path></svg>";
    public const string FundsBoxLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path fill=\"none\" d=\"M0 0h24v24H0z\"></path><path d=\"M4.00488 5.00281V19.0028H20.0049V5.00281H4.00488ZM3.00488 3.00281H21.0049C21.5572 3.00281 22.0049 3.45052 22.0049 4.00281V20.0028C22.0049 20.5551 21.5572 21.0028 21.0049 21.0028H3.00488C2.4526 21.0028 2.00488 20.5551 2.00488 20.0028V4.00281C2.00488 3.45052 2.4526 3.00281 3.00488 3.00281ZM14.7978 9.7957L13.0049 8.00281H18.0049V13.0028L16.212 11.2099L12.348 15.0739L10.2267 12.9526L7.39828 15.781L5.98407 14.3668L10.2267 10.1241L12.348 12.2454L14.7978 9.7957Z\"></path></svg>";
    public const string Swap3Line = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path fill=\"none\" d=\"M0 0h24v24H0z\"></path><path d=\"M6.00008 5.91424L3.70718 8.20714L2.29297 6.79292L7.00008 2.08582L11.7072 6.79292L10.293 8.20714L8.00008 5.91424L8.00007 11H6.00008L6.00008 5.91424ZM17.0001 9.50003C18.3808 9.50003 19.5001 8.38074 19.5001 7.00003C19.5001 5.61932 18.3808 4.50003 17.0001 4.50003C15.6194 4.50003 14.5001 5.61932 14.5001 7.00003C14.5001 8.38074 15.6194 9.50003 17.0001 9.50003ZM17.0001 11.5C14.5148 11.5 12.5001 9.48531 12.5001 7.00003C12.5001 4.51475 14.5148 2.50003 17.0001 2.50003C19.4854 2.50003 21.5001 4.51475 21.5001 7.00003C21.5001 9.48531 19.4854 11.5 17.0001 11.5ZM21.7072 17.2071L20.293 15.7929L18.0001 18.0858V13H16.0001V18.0858L13.7072 15.7929L12.293 17.2071L17.0001 21.9142L21.7072 17.2071ZM5.00008 19H9.00007L9.00008 15H5.00008L5.00008 19ZM10.0001 13C10.5524 13 11.0001 13.4477 11.0001 14V20C11.0001 20.5523 10.5524 21 10.0001 21H4.00007C3.44779 21 3.00007 20.5523 3.00008 20L3.00008 14C3.00008 13.4477 3.44779 13 4.00008 13H10.0001Z\"></path></svg>";
    public const string RefrehLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path fill=\"none\" d=\"M0 0h24v24H0z\"></path><path d=\"M5.46257 4.43262C7.21556 2.91688 9.5007 2 12 2C17.5228 2 22 6.47715 22 12C22 14.1361 21.3302 16.1158 20.1892 17.7406L17 12H20C20 7.58172 16.4183 4 12 4C9.84982 4 7.89777 4.84827 6.46023 6.22842L5.46257 4.43262ZM18.5374 19.5674C16.7844 21.0831 14.4993 22 12 22C6.47715 22 2 17.5228 2 12C2 9.86386 2.66979 7.88416 3.8108 6.25944L7 12H4C4 16.4183 7.58172 20 12 20C14.1502 20 16.1022 19.1517 17.5398 17.7716L18.5374 19.5674Z\"></path></svg>";
    public const string MoneyDollarCircleLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path fill=\"none\" d=\"M0 0h24v24H0z\"></path><path d=\"M12.0049 22.0027C6.48204 22.0027 2.00488 17.5256 2.00488 12.0027C2.00488 6.4799 6.48204 2.00275 12.0049 2.00275C17.5277 2.00275 22.0049 6.4799 22.0049 12.0027C22.0049 17.5256 17.5277 22.0027 12.0049 22.0027ZM12.0049 20.0027C16.4232 20.0027 20.0049 16.421 20.0049 12.0027C20.0049 7.58447 16.4232 4.00275 12.0049 4.00275C7.5866 4.00275 4.00488 7.58447 4.00488 12.0027C4.00488 16.421 7.5866 20.0027 12.0049 20.0027ZM8.50488 14.0027H14.0049C14.281 14.0027 14.5049 13.7789 14.5049 13.5027C14.5049 13.2266 14.281 13.0027 14.0049 13.0027H10.0049C8.62417 13.0027 7.50488 11.8835 7.50488 10.5027C7.50488 9.12203 8.62417 8.00275 10.0049 8.00275H11.0049V6.00275H13.0049V8.00275H15.5049V10.0027H10.0049C9.72874 10.0027 9.50488 10.2266 9.50488 10.5027C9.50488 10.7789 9.72874 11.0027 10.0049 11.0027H14.0049C15.3856 11.0027 16.5049 12.122 16.5049 13.5027C16.5049 14.8835 15.3856 16.0027 14.0049 16.0027H13.0049V18.0027H11.0049V16.0027H8.50488V14.0027Z\"></path></svg>";
    public const string PriceTag3Line = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path fill=\"none\" d=\"M0 0h24v24H0z\"></path><path d=\"M10.9042 2.10025L20.8037 3.51446L22.2179 13.414L13.0255 22.6063C12.635 22.9969 12.0019 22.9969 11.6113 22.6063L1.71184 12.7069C1.32131 12.3163 1.32131 11.6832 1.71184 11.2926L10.9042 2.10025ZM11.6113 4.22157L3.83316 11.9997L12.3184 20.485L20.0966 12.7069L19.036 5.28223L11.6113 4.22157ZM13.7327 10.5855C12.9516 9.80448 12.9516 8.53815 13.7327 7.7571C14.5137 6.97606 15.78 6.97606 16.5611 7.7571C17.3421 8.53815 17.3421 9.80448 16.5611 10.5855C15.78 11.3666 14.5137 11.3666 13.7327 10.5855Z\"></path></svg>";
    public const string CoinLine = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" fill=\"currentColor\"><path fill=\"none\" d=\"M0 0h24v24H0z\"></path><path d=\"M12.0049 4.00281C18.08 4.00281 23.0049 6.6891 23.0049 10.0028V14.0028C23.0049 17.3165 18.08 20.0028 12.0049 20.0028C6.03824 20.0028 1.18114 17.4116 1.00957 14.1797L1.00488 14.0028V10.0028C1.00488 6.6891 5.92975 4.00281 12.0049 4.00281ZM12.0049 16.0028C8.28443 16.0028 4.99537 14.9953 3.00466 13.4533L3.00488 14.0028C3.00488 15.885 6.88751 18.0028 12.0049 18.0028C17.0156 18.0028 20.8426 15.9723 20.9999 14.1207L21.0049 14.0028L21.0061 13.4525C19.0155 14.995 15.726 16.0028 12.0049 16.0028ZM12.0049 6.00281C6.88751 6.00281 3.00488 8.12061 3.00488 10.0028C3.00488 11.885 6.88751 14.0028 12.0049 14.0028C17.1223 14.0028 21.0049 11.885 21.0049 10.0028C21.0049 8.12061 17.1223 6.00281 12.0049 6.00281Z\"></path></svg>";
}
#endregion

#region GenerateRowNumber
public static class GenerateRowNumberExtension
{
    public static IEnumerable<TableRowWrapper<T>> GenerateRowNumber<T>(this IEnumerable<T> data, int start = 1)
    {
        foreach (var item in data)
        {
            yield return new TableRowWrapper<T>(start++, item);
        }
    }
}
#endregion

#region Enum To Badge
public static class EnumToBadgeExtension
{
    public static MarkupString ToBadgeFormat(this StatusApproval status)
    {
        string text = string.Empty;
        string type = string.Empty;

        switch (status)
        {
            case StatusApproval.None:
            case StatusApproval.NotActive:
                text = status == StatusApproval.None ? "None" : "Belum Aktif";
                type = "dark";
                break;

            case StatusApproval.Draft:
                text = StatusApproval.Draft.ToString();
                type = "primary";
                break;

            case StatusApproval.ProcessApproval:
            case StatusApproval.ProcessApprovalEdit:
                text = "Dalam Proses Approval";
                type = "warning";
                break;

            case StatusApproval.Rejected:
                text = StatusApproval.Rejected.ToString();
                type = "danger";
                break;

            case StatusApproval.Approved:
                text = StatusApproval.Approved.ToString();
                type = "success";
                break;

            case StatusApproval.Active:
            case StatusApproval.ActiveEdit:
                text = "Aktif";
                type = "success";
                break;

            case StatusApproval.Canceled:
                text = StatusApproval.Canceled.ToString();
                type = "danger";
                break;

            case StatusApproval.Pending:
                text = "Pending";
                type = "warning";
                break;

            case StatusApproval.FormSent:
                text = "Form Sent";
                type = "info";
                break;

            case StatusApproval.Completed:
                text = "Completed";
                type = "success";
                break;

            case StatusApproval.UnPaid:
                text = "Belum Bayar";
                type = "danger";
                break;

            case StatusApproval.Paid:
                text = "Sudah Bayar";
                type = "success";
                break;

            case StatusApproval.Unverificated:
                text = "Belum Diverifikasi";
                type = "danger";
                break;

            case StatusApproval.Verificated:
                text = "Sudah Diverifikasi";
                type = "success";
                break;
        }

        return new MarkupString($"<span class=\"badge badge-light-{type} p-3\">{text}</span>");
    }
}
#endregion

#region Other
public static class OtherExtension
{
    public static int GetStartRowNumber(this ListRequest request)
    {
        int page = request.Start ?? 0;
        int pageSize = request.Length ?? 0;
        return ((page - 1) * pageSize) + 1;
    }

    public static (int Years, int Months, int Days) GetServicePeriod(DateTime startDate, DateTime endDate)
    {
        int years = endDate.Year - startDate.Year;
        int months = endDate.Month - startDate.Month;
        int days = endDate.Day - startDate.Day;

        if (days < 0)
        {
            months--;
            days += DateTime.DaysInMonth(endDate.AddMonths(-1).Year, endDate.AddMonths(-1).Month);
        }

        if (months < 0)
        {
            years--;
            months += 12;
        }

        return (years, months, days);
    }
}
#endregion

#region Static Method
public static class StaticMethod
{
    public static int GetStartRowNumber(int page, int pageSize)
    {
        return ((page - 1) * pageSize) + 1;
    }

    public static string GetExtension(string filename)
    {
        var arr = filename.Split('.');
        return $".{arr.LastOrDefault()}";
    }

    public static int[] GetPageSize(List<int> items = null, bool replace = false)
    {
        items ??= [];

        List<int> list = [10, 20, 50, 100];
        if (items.Count > 0)
        {
            if (replace)
                list = items;
            else
                list.AddRange(items);
        }
        return [.. list.OrderBy(a => a)];
    }
}
#endregion

#region String Format
public static class StringFormatExtension
{
    public static string ToBadgeFormat(this StatusApproval status, Dictionary<StatusApproval, string> customText = null)
    {
        string text = string.Empty;
        string type = string.Empty;

        switch (status)
        {
            case StatusApproval.None:
            case StatusApproval.NotActive:
                text = status == StatusApproval.None ? "None" : "Belum Aktif";
                type = "dark";
                break;

            case StatusApproval.Draft:
                text = StatusApproval.Draft.ToString();
                type = "primary";
                break;

            case StatusApproval.ProcessApproval:
            case StatusApproval.ProcessApprovalEdit:
                text = "Dalam Proses Approval";
                type = "warning";
                break;

            case StatusApproval.Rejected:
                text = StatusApproval.Rejected.ToString();
                type = "danger";
                break;

            case StatusApproval.Expired:
                text = StatusApproval.Expired.ToString();
                type = "danger";
                break;

            case StatusApproval.Approved:
                text = StatusApproval.Approved.ToString();
                type = "success";
                break;

            case StatusApproval.Active:
            case StatusApproval.ActiveEdit:
                text = "Aktif";
                type = "success";
                break;

            case StatusApproval.Canceled:
                text = StatusApproval.Canceled.ToString();
                type = "danger";
                break;

            case StatusApproval.Pending:
                text = "Pending";
                type = "warning";
                break;

            case StatusApproval.FormSent:
                text = "Form Sent";
                type = "info";
                break;

            case StatusApproval.Completed:
                text = "Completed";
                type = "success";
                break;

            case StatusApproval.UnPaid:
                text = "Belum Bayar";
                type = "danger";
                break;

            case StatusApproval.Paid:
                text = "Sudah Bayar";
                type = "success";
                break;

            case StatusApproval.Unverificated:
                text = "Belum Diverifikasi";
                type = "danger";
                break;

            case StatusApproval.Verificated:
                text = "Sudah Diverifikasi";
                type = "success";
                break;
        }

        if (customText is not null && customText.TryGetValue(status, out string value))
            text = value;

        return $"<span class=\"badge badge-light-{type} p-3\">{text}</span>";
    }

    public static string ToBadgeFormat(this ParticipantStatus status)
    {
        string text = string.Empty;
        string type = string.Empty;

        switch (status)
        {
            case ParticipantStatus.None:
            case ParticipantStatus.NonActive:
                text = status == ParticipantStatus.None ? "None" : "Belum Aktif";
                type = "dark";
                break;

            case ParticipantStatus.Active:
                text = "Aktif";
                type = "success";
                break;

            case ParticipantStatus.Passive:
                text = "Pasif";
                type = "primary";
                break;

            case ParticipantStatus.Retired:
                text = "Pensiun";
                type = "danger";
                break;

            case ParticipantStatus.PassedAway:
                text = "Meninggal";
                type = "danger";
                break;

            case ParticipantStatus.BenefitClaimed:
                text = "Habis Manfaat";
                type = "warning";
                break;
        }

        return $"<span class=\"badge badge-light-{type} p-3\">{text}</span>";
    }

    public static string ToStringFormat(this SourceOfFundType sourceOfFundType)
    {
        return sourceOfFundType switch
        {
            SourceOfFundType.Regular => "Reguler",
            SourceOfFundType.Voluntary => "Sukarela",
            SourceOfFundType.None => "-",
            _ => "-"
        };
    }
}
#endregion