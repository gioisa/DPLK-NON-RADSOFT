using EntityFrameworkCore.Scaffolding.Handlebars;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

public partial class CodeTemplate
{
    public static (bool success, string key, object val) GenerateAPICQRS(ICSharpHelper cSharpHelper, string current_namespace, IModel model, Microsoft.Extensions.Options.IOptions<HandlebarsScaffoldingOptions> _options)
    {
        var sb = new Microsoft.EntityFrameworkCore.Infrastructure.IndentedStringBuilder();
        string project_name = current_namespace + ".Data";
        string project_path = Directory.GetCurrentDirectory();
        string template_path = Path.Combine(project_path, "CodeTemplates", "CSharpService", "Backend", "API.hbs");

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

                string target_path = Path.Combine(project_path, "Generated", "API");
                if (!Directory.Exists(target_path))
                    Directory.CreateDirectory(target_path);

                string service_file = Path.Combine(target_path, $"{entityType.Name}Controller.cs");

                var _template = template;

                _template = _template.Replace("{{name}}", entityType.Name);
                _template = _template.Replace("{{model}}", entityType.Name);

                if (list_properties.Any(d => d.Name.ToLower() == "active"))
                    _template = _template
                        .Replace("{{>master}}", "")
                        .Replace("{{<master}}", "");
                else
                    _template = RemoveText(_template, "{{>master}}", "{{<master}}");

                string primary_type = list_properties
                    .Where(d => d.IsPrimaryKey())
                    .Select(d => cSharpHelper.Reference(d.ClrType))
                    .FirstOrDefault()!;
                if (string.IsNullOrWhiteSpace(primary_type))
                    primary_type = list_properties
                        .Where(d => d.Name.ToLower() == "id")
                        .Select(d => cSharpHelper.Reference(d.ClrType))
                        .FirstOrDefault()!;

                _template = _template.Replace("{{primary_key_type}}", primary_type);

                using (StreamWriter outputFile = new StreamWriter(service_file))
                {
                    outputFile.WriteLine(_template);
                }
            }
        }

        var onDTOGenerate = sb.ToString();
        return (true, "on-Services-Generate", onDTOGenerate);
    }
}
