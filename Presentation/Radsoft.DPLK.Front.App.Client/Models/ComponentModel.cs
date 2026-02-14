namespace Radsoft.DPLK.Front.App.Client.Models;

#region Enum
public enum MasterValueElementType
{
    Select,
    Radio,
    AutoComplete
}
#endregion

#region Table Row
public class TableRowWrapper<T>
{
    public Guid Id { get; set; }
    public int No { get; set; }
    public T Data { get; set; }
    public bool IsChecked { get; set; }

    public TableRowWrapper()
    {

    }

    public TableRowWrapper(int no, T data)
    {
        Id = Guid.NewGuid();
        No = no;
        Data = data;
        IsChecked = false;
    }
}
#endregion

#region Filter Select
public class FilterSelect
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public FilterSelect(string key, string value)
    {
        Key = key;
        Value = value;
    }
}
#endregion

#region File Model
public class FileViewModel
{
    public int No { get; set; }
    public Guid Id { get; set; } = Guid.Empty;
    public string Kode { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Filename { get; set; }
    public bool IsLoading { get; set; } = false;
    public bool IsUploaded { get; set; } = false;
    public bool IsMandatory { get; set; } = false;
    public string MimeType { get; set; }
    public string Base64 { get; set; }
    public byte[] FileBytes { get; set; }
    public List<string> AcceptTypes { get; set; }
    public long Size { get; set; } = 0;
    public List<FileViewModel> Items { get; set; } = [];


    public FileViewModel()
    {

    }

    public FileViewModel(int no, string kode, string title, string description, bool isMandatory, List<string> acceptTypes, long size = 0)
    {
        No = no;
        Kode = kode;
        Title = title;
        Description = description;
        IsMandatory = isMandatory;
        AcceptTypes = acceptTypes;
        Size = size;
    }

    public string GetAcceptType()
    {
        return string.Join(", ", AcceptTypes);
    }
}

public class FileModelWrapper<T>
{
    public Guid Id { get; set; }
    public T Data { get; set; }
    public string Filename { get; set; }
    public bool IsLoading { get; set; }
    public bool IsUploaded { get; set; }

    public FileModelWrapper()
    {

    }

    public FileModelWrapper(T data)
    {
        Id = Guid.NewGuid();
        Data = data;
        Filename = string.Empty;
        IsLoading = false;
        IsUploaded = false;
    }
}
#endregion

#region Login Model
public class LoginModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}
#endregion

#region Menu
public class MenuModel
{
    public string Title { get; set; }
    public string Navigation { get; set; }
    public bool IsActive { get; set; }
    public List<MenuModel> Items { get; set; } = [];

    public MenuModel()
    {

    }

    public MenuModel(string title, string navigation)
    {
        Title = title;
        Navigation = navigation;
        IsActive = false;
    }

    public MenuModel(string title, string navigation, List<MenuModel> items)
    {
        Title = title;
        Navigation = navigation;
        IsActive = false;
        Items = items;
    }
}
#endregion

#region Config
public class SettingConfig
{
    public int IdleTimeMinutes { get; set; }
    public int MaxLoginRetry { get; set; }
    public string PasswordDefault { get; set; }
    public int PasswordExpiredDays { get; set; }
    public int PasswordMinimumLength { get; set; }
    public bool PasswordMinimumOneNumber { get; set; }
    public bool PasswordMinimumSpecialCharacter { get; set; }
    public bool PasswordMinimumUpperLowerCaseLetter { get; set; }
    public bool PasswordResetFirstLogin { get; set; }
    public int SessionExpiredMinutes { get; set; }
    public int UserExpiredDays { get; set; }
}

public class EmailConfig
{
    public string Smtp { get; set; }
    public string Sender { get; set; }
    public string Password { get; set; }
    public int Port { get; set; }
}
#endregion
