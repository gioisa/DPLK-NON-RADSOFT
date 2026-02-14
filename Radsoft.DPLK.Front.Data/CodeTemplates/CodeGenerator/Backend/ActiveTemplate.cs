using EntityFrameworkCore.Scaffolding.Handlebars;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

public partial class CodeTemplate
{
    public static (bool success, string key, object val) GenerateActive(ICSharpHelper cSharpHelper, string current_namespace, IModel model, Microsoft.Extensions.Options.IOptions<HandlebarsScaffoldingOptions> _options)
    {
        var sb = new Microsoft.EntityFrameworkCore.Infrastructure.IndentedStringBuilder();
        string project_name = current_namespace + ".Data";
        string project_path = Directory.GetCurrentDirectory();
        string template_path = Path.Combine(project_path, "CodeTemplates", "CSharpService", "Backend", "Active.hbs");

        if (!File.Exists(template_path))
            return (false, null, null);

        var template = File.ReadAllText(template_path);
        template = template.Replace("{{namespace}}", current_namespace);

        using (sb.Indent())
        using (sb.Indent())
        {
            foreach (var entityType in model.GetScaffoldEntityTypes(_options.Value))
            {
                var list_properties = entityType.GetProperties();

                if (list_properties.Any(d => d.Name.ToLower() == "active"))
                {
                    string target_path = Path.Combine(project_path, "Generated", "Backend", $"{entityType.Name}", "Command");
                    if (!Directory.Exists(target_path))
                        Directory.CreateDirectory(target_path);

                    string code_file = Path.Combine(target_path, $"Active{entityType.Name}Handler.cs");
                    
                    var _template = template;

                    string primary_type = list_properties
                        .Where(d => d.IsPrimaryKey())
                        .Select(d => cSharpHelper.Reference(d.ClrType))
                        .FirstOrDefault()!;
                    if (string.IsNullOrWhiteSpace(primary_type))
                        primary_type = list_properties
                            .Where(d => d.Name.ToLower() == "id")
                            .Select(d => cSharpHelper.Reference(d.ClrType))
                            .FirstOrDefault()!;

                    string primary_name = list_properties
                        .Where(d => d.IsPrimaryKey())
                        .Select(d => d.Name)
                        .FirstOrDefault()!;
                    if (string.IsNullOrWhiteSpace(primary_name))
                        primary_name = "Id";

                    _template = _template.Replace("{{primary_key_type}}", primary_type);
                    _template = _template.Replace("{{primary_key_name}}", primary_name);
                    _template = _template.Replace("{{name}}", entityType.Name);
                    _template = _template.Replace("{{model}}", entityType.Name);

                    var update_by = CheckUpdateBy(list_properties);
                    var update_date = CheckUpdateDate(list_properties);

                    if (update_by.Have)
                    {
                        _template = _template.Replace("{{>update_by}}", "").Replace("{{<update_by}}", "");
                        _template = _template.Replace("{{update_by_name}}", update_by.Value);
                    }
                    else
                        _template = RemoveText(_template, "{{>update_by}}", "{{<update_by}}");

                    if (update_date.Have)
                    {
                        _template = _template.Replace("{{>update_date}}", "").Replace("{{<update_date}}", "");
                        _template = _template.Replace("{{update_date_name}}", update_date.Value);
                    }
                    else
                        _template = RemoveText(_template, "{{>update_date}}", "{{<update_date}}");

                    using (StreamWriter outputFile = new StreamWriter(code_file))
                    {
                        outputFile.WriteLine(_template);
                    }
                }
            }
        }

        var onDTOGenerate = sb.ToString();
        return (true, "on-Services-Generate", onDTOGenerate);
    }
}
