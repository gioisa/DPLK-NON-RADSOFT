using EntityFrameworkCore.Scaffolding.Handlebars;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

public partial class CodeTemplate
{
    public static (bool success, string key, object val) GenerateGetList(ICSharpHelper cSharpHelper, string current_namespace, IModel model, Microsoft.Extensions.Options.IOptions<HandlebarsScaffoldingOptions> _options)
    {
        var sb = new Microsoft.EntityFrameworkCore.Infrastructure.IndentedStringBuilder();
        string project_name = current_namespace + ".Data";
        string project_path = Directory.GetCurrentDirectory();
        string template_path = Path.Combine(project_path, "CodeTemplates", "CSharpService", "Backend", "GetList.hbs");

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

                string target_path = Path.Combine(project_path, "Generated", "Backend", $"{entityType.Name}", "Query");
                if (!Directory.Exists(target_path))
                    Directory.CreateDirectory(target_path);
                
                string code_file = Path.Combine(target_path, $"Get{entityType.Name}ListHandler.cs");

                var _template = template;

                string primary_name = list_properties
                    .Where(d => d.IsPrimaryKey())
                    .Select(d => d.Name)
                    .FirstOrDefault()!;
                if (string.IsNullOrWhiteSpace(primary_name))
                    primary_name = "Id";

                _template = _template.Replace("{{primary_key_name}}", primary_name);
                _template = _template.Replace("{{name}}", entityType.Name);
                _template = _template.Replace("{{model}}", entityType.Name);

                string case_templates = "";
                foreach (var d in list_properties)
                {
                    string type = cSharpHelper.Reference(d.ClrType);
                    if (type.ToLower().Contains("point") || type.ToLower().Contains("geometry"))
                        continue;

                    string tab4 = "\t\t\t\t";
                    string tab5 = "\t\t\t\t\t";
                    string tab6 = "\t\t\t\t\t\t";
                    string tab7 = "\t\t\t\t\t\t\t";

                    string case_template = "";
                    case_template += $"{tab4}case \"{d.Name.ToLower()}\":" + Environment.NewLine;
                    case_template += $"{tab5}if(is_where)" + Environment.NewLine;
                    case_template += $"{tab5}{{" + Environment.NewLine;

                    type = type.Replace("?", "");

                    switch (type)
                    {
                        case "string":
                            case_template += $"{tab6}result_where = (d => d.{d.Name}.Trim().ToLower().Contains(search));" + Environment.NewLine;
                            break;

                        case "byte[]":
                            case_template += $"{tab6}result_where = (d => d.{d.Name} == System.Text.Encoding.UTF8.GetBytes(search));" + Environment.NewLine;
                            break;

                        case "Guid":
                            case_template += $"{tab6}if ({type}.TryParse(search, out var _{d.Name}))" + Environment.NewLine;
                            case_template += $"{tab7}result_where = (d => d.{d.Name} == _{d.Name});" + Environment.NewLine;
                            case_template += $"{tab6}else" + Environment.NewLine;
                            case_template += $"{tab7}result_where = (d => d.{d.Name} == Guid.Empty);" + Environment.NewLine;
                            break;

                        default:
                            case_template += $"{tab6}if ({type}.TryParse(search, out var _{d.Name}))" + Environment.NewLine;
                            case_template += $"{tab7}result_where = (d => d.{d.Name} == _{d.Name});" + Environment.NewLine;
                            break;
                    }

                    case_template += $"{tab5}}}" + Environment.NewLine;
                    case_template += $"{tab5}else" + Environment.NewLine;
                    case_template += $"{tab6}result_order = (d => d.{d.Name});" + Environment.NewLine;
                    case_template += $"{tab5}break;" + Environment.NewLine;
                    case_templates += case_template + Environment.NewLine;
                }

                _template = _template.Replace("{{case_expression}}", case_templates);

                using (StreamWriter outputFile = new StreamWriter(code_file))
                {
                    outputFile.WriteLine(_template);
                }
            }
        }

        var onDTOGenerate = sb.ToString();
        return (true, "on-Services-Generate", onDTOGenerate);
    }
}
