using System.Text.Json;
using Radsoft.DPLK.Front.Shared.Model;

namespace Radsoft.DPLK.Front.Shared;

public static class CompareMethod
{
    public static List<CompareData> DoCompareData(object lama, object baru)
    {
        var result = new List<CompareData>();
        var lamaProps = lama.GetType().GetProperties().ToList();
        var baruProps = baru.GetType().GetProperties().ToList();
        var join = (from a in baruProps
                    join b in lamaProps
                    on a.Name equals b.Name
                    select new CompareData
                    {
                        Field = a.Name,
                        Type = ParseType(a.PropertyType),
                        BeforeValue = ConvertToJsonOrString(a.PropertyType, lama.GetType().GetProperty(a.Name).GetValue(lama, null), a.PropertyType.FullName.Contains("MasterValueReferenceModel")),
                        BeforeValueText = string.Empty,
                        AfterValue = ConvertToJsonOrString(a.PropertyType, baru.GetType().GetProperty(a.Name).GetValue(baru, null), a.PropertyType.FullName.Contains("MasterValueReferenceModel")),
                        AfterValueText = string.Empty
                    }).ToList();

        var fieldObject = join.Where(_ => _.Type.Contains("MasterValueReferenceModel")).ToList();
        foreach (var item in fieldObject)
        {
            if (item.Type.Equals("MasterValueReferenceModel"))
            {
                var objBefore = JsonSerializer.Deserialize<MasterValueReferenceModel>(item.BeforeValue);
                var objAfter = JsonSerializer.Deserialize<MasterValueReferenceModel>(item.AfterValue);

                item.Field = item.Field + "Code";
                item.BeforeValue = objBefore.Code;
                item.BeforeValueText = objBefore.Value;
                item.AfterValue = objAfter.Code;
                item.AfterValueText = objAfter.Value;
            }
        }

        return join.Where(_ => _.BeforeValue != _.AfterValue).ToList();
    }

    private static string ConvertToJsonOrString(Type type, object obj, bool isObject)
    {
        string result = string.Empty;
        string dataType = ParseType(type);

        if (obj == null)
            return result;

        if (isObject)
            result = JsonSerializer.Serialize(obj);
        else
        {
            if (dataType.Equals("DateTime"))
                result = (obj as DateTime?)?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;
            else if (dataType.Equals("decimal"))
                result = (obj as decimal?)?.ToTruncate().ToString() ?? string.Empty;
            else
                result = obj.ToString();
        }
        return result;
    }

    public static string ParseType(Type type)
    {
        string typename = type.FullName.ToLower();
        if (typename.Contains("mastervaluereferencemodel"))
            return "MasterValueReferenceModel";
        else if (typename.Contains("guid"))
            return "Guid";
        else if (typename.Contains("boolean"))
            return "bool";
        else if (typename.Contains("datetime"))
            return "DateTime";
        else if (typename.Contains("dateonly"))
            return "DateOnly";
        else if (typename.Contains("decimal"))
            return "decimal";
        else if (typename.Contains("double"))
            return "double";
        else if (typename.Contains("int16"))
            return "short";
        else if (typename.Contains("int32"))
            return "int";
        else if (typename.Contains("int64"))
            return "long";
        else if (typename.Contains("single"))
            return "float";
        else if (typename.Contains("string"))
            return "string";
        else if (typename.Contains("byte[]"))
            return "byte[]";
        else
            return type.FullName;
    }

    public static bool CheckIsFieldChanged(List<CompareDataWrapper> data, string section, string field)
    {
        return data.Any(_ => _.Section == section && _.Items.Any(__ => __.Field == field));
    }

    public static string GetValueChanged(List<CompareDataWrapper> data, string section, string field, string defaultValue, Dictionary<string, Func<string, string>> fieldSpecialCase = null)
    {
        string result = defaultValue;
        var _data = data.Where(_ => _.Section == section).SelectMany(_ => _.Items).Where(_ => _.Field == field).FirstOrDefault();
        if (_data != null)
        {
            result = string.IsNullOrEmpty(_data.AfterValueText) ? _data.AfterValue : _data.AfterValueText;

            switch (_data.Type)
            {
                case "DateTime":
                    if (DateTime.TryParse(_data.AfterValue, out DateTime parseResult))
                        result = parseResult.ToString("dd MMMM yyyy");
                    break;

                case "decimal":
                    if (decimal.TryParse(_data.AfterValue, out decimal decimalParseResult))
                        result = decimalParseResult.ToCurrencyFormat(null);
                    break;
            }

            if (fieldSpecialCase != null && fieldSpecialCase.TryGetValue(field, out Func<string, string> valueFunc))
                result = valueFunc(_data.AfterValue);
        }

        return result;
    }
}
