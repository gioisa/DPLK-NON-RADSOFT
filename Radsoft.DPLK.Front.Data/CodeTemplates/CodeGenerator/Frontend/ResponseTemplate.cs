using EntityFrameworkCore.Scaffolding.Handlebars;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

public partial class CodeTemplate
{
    public static (bool success, string key, object val) GenerateInfrastructureResponse(ICSharpHelper cSharpHelper, string current_namespace, IModel model, Microsoft.Extensions.Options.IOptions<HandlebarsScaffoldingOptions> _options)
    {
        var sb = new Microsoft.EntityFrameworkCore.Infrastructure.IndentedStringBuilder();
        string project_name = current_namespace + ".Data";
        string project_path = Directory.GetCurrentDirectory();
        string template_path = Path.Combine(project_path, "CodeTemplates", "CSharpService", "Frontend", "Response.hbs");

        if (!File.Exists(template_path))
            return (false, null, null);

        var template = File.ReadAllText(template_path);
        template = template.Replace("{{namespace}}", current_namespace);

        List<string> exclude_attributes =
        [
            "dblastupdate",
            "dbuserhost",
            "dbusername",
            "dbts"
        ];

        using (sb.Indent())
        using (sb.Indent())
        {
            foreach (var entityType in model.GetScaffoldEntityTypes(_options.Value))
            {
                var list_properties = entityType.GetProperties();

                string target_path = Path.Combine(project_path, "Generated", "Frontend", $"{entityType.Name}");
                if (!Directory.Exists(target_path))
                    Directory.CreateDirectory(target_path);

                string response_file = Path.Combine(target_path, $"{entityType.Name}Response.cs");

                var _template = template;

                _template = _template.Replace("{{name}}", entityType.Name);

                string attributes = "";
                foreach (var d in list_properties.Where(a => !exclude_attributes.Contains(a.Name.ToLower())).ToList())
                {
                    attributes += $"\tpublic {cSharpHelper.Reference(d.ClrType)} {d.Name} {{ get; set; }}" + Environment.NewLine;
                }

                _template = _template.Replace("{{attributes}}", attributes);
                
                using (StreamWriter outputFile = new StreamWriter(response_file))
                {
                    outputFile.WriteLine(_template);
                }
            }
        }

        var onDTOGenerate = sb.ToString();
        return (true, "on-Services-Generate", onDTOGenerate);
    }
}
