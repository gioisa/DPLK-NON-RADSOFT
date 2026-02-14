using EntityFrameworkCore.Scaffolding.Handlebars;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Scaffolding;
using Microsoft.Extensions.Options;

namespace Radsoft.DPLK.Front.Data.CodeTemplates.CodeGenerator;

internal class CodeGenerator : HbsCSharpDbContextGenerator
{
    private readonly IOptions<HandlebarsScaffoldingOptions> _options;

    public CodeGenerator(
        IProviderConfigurationCodeGenerator providerConfigurationCodeGenerator,
        IAnnotationCodeGenerator annotationCodeGenerator,
        IDbContextTemplateService dbContextTemplateService,
        IEntityTypeTransformationService entityTypeTransformationService,
        ICSharpHelper cSharpHelper,
        IOptions<HandlebarsScaffoldingOptions> options)
        :
        base(
            providerConfigurationCodeGenerator,
            annotationCodeGenerator,
            dbContextTemplateService,
            entityTypeTransformationService,
            cSharpHelper,
            options
        )
    {
        _options = options;
    }

    protected override void GenerateClass(IModel model, string contextName, string connectionString, bool suppressConnectionStringWarning, bool suppressOnConfiguring)
    {
        var _namespace = GetType().Namespace;
        _namespace = _namespace.Replace(".Data.CodeTemplates.CodeGenerator", "");

        ResetModel();

        //Backend
        CodeTemplate.GenerateAPICQRS(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateActive(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateAdd(_namespace, model, _options);
        CodeTemplate.GenerateDelete(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateEdit(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateGetByID(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateGetList(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateRequestCQRS(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateResponseCQRS(CSharpHelper, _namespace, model, _options);

        //Frontend
        CodeTemplate.GenerateInfrastructureInterface(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateInfrastructureRequest(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateInfrastructureResponse(CSharpHelper, _namespace, model, _options);
        CodeTemplate.GenerateInfrastructureService(CSharpHelper, _namespace, model, _options);

        base.GenerateClass(model, contextName, connectionString, suppressConnectionStringWarning, suppressOnConfiguring);
    }

    private void ResetModel()
    {
        var dirInfoModel = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), "Model"));
        if (dirInfoModel is not null && dirInfoModel.Exists)
        {
            foreach (var file in dirInfoModel.EnumerateFiles())
            {
                file.Delete();
            }
        }

        var dirInfoApi = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), "Generated", "API"));
        if (dirInfoApi is not null && dirInfoApi.Exists)
        {
            foreach (var file in dirInfoApi.EnumerateFiles())
            {
                file.Delete();
            }
        }

        var dirInfoBackend = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), "Generated", "Backend"));
        if (dirInfoBackend is not null && dirInfoBackend.Exists)
        {
            foreach (var directory in dirInfoBackend.EnumerateDirectories())
            {
                directory.Delete(true);
            }
        }

        var dirInfoFrontend = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), "Generated", "Frontend"));
        if (dirInfoFrontend is not null && dirInfoFrontend.Exists)
        {
            foreach (var directory in dirInfoFrontend.EnumerateDirectories())
            {
                directory.Delete(true);
            }
        }
    }
}
