using System.Text.RegularExpressions;

namespace Radsoft.DPLK.Front.Shared.Model;

public class MasterValueReferenceModel
{
    public Guid Id { get; set; }
    public long CoreId { get; set; }
    public string Code { get; set; }
    public string Value { get; set; }

    public MasterValueReferenceModel()
    {

    }

    public MasterValueReferenceModel(string code)
    {
        Id = Guid.Empty;
        CoreId = 0;
        Code = code;
        Value = string.Empty;
    }

    public MasterValueReferenceModel(Guid id, long coreId, string code, string value)
    {
        Id = id;
        CoreId = coreId;
        Code = code;
        Value = value;
    }

    public MasterValueReferenceModel Clone() => new(Id, CoreId, Code, Value);

    /// <summary>
    /// Mengambil value tanpa HTML tag
    /// </summary>
    public string GetValueWithoutHtml()
    {
        if (string.IsNullOrEmpty(Value))
            return string.Empty;

        // Strip HTML tags menggunakan regex
        return Regex.Replace(Value, "<.*?>", string.Empty).Trim();
    }
}
