using EntityFrameworkCore.Scaffolding.Handlebars;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

public partial class CodeTemplate
{
    public static (bool success, string key, object val) GenerateAdd(string current_namespace, IModel model, Microsoft.Extensions.Options.IOptions<HandlebarsScaffoldingOptions> _options)
    {
        var sb = new Microsoft.EntityFrameworkCore.Infrastructure.IndentedStringBuilder();
        string project_name = current_namespace + ".Data";
        string project_path = Directory.GetCurrentDirectory();
        string template_path = Path.Combine(project_path, "CodeTemplates", "CSharpService", "Backend", "Add.hbs");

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

                string target_path = Path.Combine(project_path, "Generated", "Backend", $"{entityType.Name}", "Command");
                if (!Directory.Exists(target_path))
                    Directory.CreateDirectory(target_path);

                string code_file = Path.Combine(target_path, $"Add{entityType.Name}Handler.cs");

                var code = template;

                code = code.Replace("{{name}}", entityType.Name);
                code = code.Replace("{{model}}", entityType.Name);

                var create_by = CheckCreateBy(list_properties);
                var create_date = CheckCreateDate(list_properties);

                if (create_by.Have)
                {
                    code = code.Replace("{{>create_by}}", "").Replace("{{<create_by}}", "");
                    code = code.Replace("{{create_by_name}}", create_by.Value);
                }
                else
                    code = RemoveText(code, "{{>create_by}}", "{{<create_by}}");

                if (create_date.Have)
                {
                    code = code.Replace("{{>create_date}}", "").Replace("{{<create_date}}", "");
                    code = code.Replace("{{create_date_name}}", create_date.Value);
                }
                else
                    code = RemoveText(code, "{{>create_date}}", "{{<create_date}}");

                using (StreamWriter outputFile = new StreamWriter(code_file))
                {
                    outputFile.WriteLine(code);
                }
            }
        }

        var onDTOGenerate = sb.ToString();
        return (true, "on-Services-Generate", onDTOGenerate);
    }
}
