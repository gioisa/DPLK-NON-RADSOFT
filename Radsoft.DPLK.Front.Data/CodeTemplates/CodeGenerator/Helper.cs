using Microsoft.EntityFrameworkCore.Metadata;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

public partial class CodeTemplate
{
    public static string RemoveText(string STR, string FirstString, string LastString)
    {
        string FinalString;
        int Pos1 = STR.IndexOf(FirstString) + FirstString.Length;
        int Pos2 = STR.IndexOf(LastString);
        FinalString = STR.Remove(Pos1, Pos2 - Pos1);
        FinalString = FinalString.Replace(FirstString, "");
        FinalString = FinalString.Replace(LastString, "");
        return FinalString;
    }

    public static (bool Have, string Value) CheckCreateBy(IEnumerable<IProperty> list_properties)
    {
        List<string> create_by =
        [
            "createby",
            "create_by",
            "createdby",
            "created_by"
        ];
        var properties = list_properties
            .Where(d => create_by.Contains(d.Name.ToLower()))
            .FirstOrDefault();
        if (properties != null)
            return (true, properties.Name);

        return (false, "");
    }

    public static (bool Have, string Value) CheckCreateDate(IEnumerable<IProperty> list_properties)
    {
        List<string> create_by =
        [
            "createdate",
            "create_date",
            "createddate",
            "created_date",
            "create_at",
            "createat",
            "created_at",
            "createdat"
        ];
        var properties = list_properties
            .Where(d => create_by.Contains(d.Name.ToLower()))
            .FirstOrDefault();
        if (properties != null)
            return (true, properties.Name);

        return (false, "");
    }

    public static (bool Have, string Value) CheckUpdateBy(IEnumerable<IProperty> list_properties)
    {
        List<string> create_by =
        [
            "updateby",
            "update_by",
            "updatedby",
            "updated_by"
        ];
        var properties = list_properties
            .Where(d => create_by.Contains(d.Name.ToLower()))
            .FirstOrDefault();
        if (properties != null)
            return (true, properties.Name);

        return (false, "");
    }

    public static (bool Have, string Value) CheckUpdateDate(IEnumerable<IProperty> list_properties)
    {
        List<string> create_by =
        [
            "updatedate",
            "update_date",
            "updateddate",
            "updated_date",
            "update_at",
            "updateat",
            "updated_at",
            "updatedat"
        ];
        var properties = list_properties
            .Where(d => create_by.Contains(d.Name.ToLower()))
            .FirstOrDefault();
        if (properties != null)
            return (true, properties.Name);

        return (false, "");
    }
}
