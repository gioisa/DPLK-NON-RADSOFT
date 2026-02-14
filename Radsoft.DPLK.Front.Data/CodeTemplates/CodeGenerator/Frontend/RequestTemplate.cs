using EntityFrameworkCore.Scaffolding.Handlebars;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

public partial class CodeTemplate
{
    public static (bool success, string key, object val) GenerateInfrastructureRequest(ICSharpHelper cSharpHelper, string current_namespace, IModel model, Microsoft.Extensions.Options.IOptions<HandlebarsScaffoldingOptions> _options)
    {
        var sb = new Microsoft.EntityFrameworkCore.Infrastructure.IndentedStringBuilder();
        string project_name = current_namespace + ".Data";
        string project_path = Directory.GetCurrentDirectory();
        string template_path = Path.Combine(project_path, "CodeTemplates", "CSharpService", "Frontend", "Request.hbs");

        if (!File.Exists(template_path))
            return (false, null, null);

        var template = File.ReadAllText(template_path);
        template = template.Replace("{{namespace}}", current_namespace);

        List<string> exclude_attributes =
        [
            "id",
            "createby",
            "create_by",
            "createdby",
            "created_by",
            "createdate",
            "create_date",
            "createddate",
            "created_date",
            "create_at",
            "createat",
            "created_at",
            "createdat",
            "updateby",
            "update_by",
            "updatedby",
            "updated_by",
            "updatedate",
            "update_date",
            "updateddate",
            "updated_date",
            "update_at",
            "updateat",
            "updated_at",
            "updatedat",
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
                List<string> _exclude_attributes = [.. exclude_attributes];

                var list_properties = entityType.GetProperties();

                _exclude_attributes.Add(list_properties.Where(a => a.IsPrimaryKey()).Select(a => a.Name.ToLower()).FirstOrDefault());

                string target_path = Path.Combine(project_path, "Generated", "Frontend", $"{entityType.Name}");
                if (!Directory.Exists(target_path))
                    Directory.CreateDirectory(target_path);

                string request_file = Path.Combine(target_path, $"{entityType.Name}Request.cs");

                var _template = template;
                
                _template = _template.Replace("{{name}}", entityType.Name);
                
                string attributes = "";
                foreach (var d in list_properties.Where(d => !_exclude_attributes.Contains(d.Name.ToLower())).ToList())
                {
                    string type = cSharpHelper.Reference(d.ClrType);
                    string attribute = "";

                    if (!d.IsNullable)
                        attribute = "\t[Required]" + Environment.NewLine;
                    
                    attribute += $"\tpublic {type} {d.Name} {{ get; set; }}";
                    attributes += (attribute + Environment.NewLine);

                    //if (d.IsPrimaryKey())
                    //{
                    //    if (type == "string")
                    //    {
                    //        attributes += attribute + Environment.NewLine;
                    //    }
                    //    continue;
                    //}
                    //if (!exclude_attributes.Contains(d.Name.ToLower()))
                    //{
                    //    attributes += attribute + Environment.NewLine;
                    //}
                }

                _template = _template.Replace("{{attributes}}", attributes);

                using (StreamWriter outputFile = new StreamWriter(request_file))
                {
                    outputFile.WriteLine(_template);
                }
            }
        }

        var onDTOGenerate = sb.ToString();
        return (true, "on-Services-Generate", onDTOGenerate);
    }
}
