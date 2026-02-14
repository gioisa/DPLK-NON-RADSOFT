using Asp.Versioning;
using Hangfire;
using HangfireBasicAuthenticationFilter;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Radsoft.DPLK.Front.API.Handler;
using Radsoft.DPLK.Front.Core;
using Radsoft.DPLK.Front.Core.Helpers;
using Radsoft.DPLK.Front.Data;
using Scalar.AspNetCore;
using Serilog;
using System.Globalization;
using System.Text;

namespace Radsoft.DPLK.Front.API;

public class Program
{
    public static void Main(string[] args)
    {
        var defaultCorsPolicyName = "Radsoft.DPLK.Front";
        var builder = WebApplication.CreateBuilder(args);
        var key = Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("ApplicationConfig:SecretKey"));
        var syncHour = builder.Configuration.GetValue<int>("ApplicationConfig:Integration:SyncHour");

        #region Logger
        var logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .ReadFrom.Configuration(builder.Configuration)
            .WriteTo.File(
                path: Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Log", "Application_.log"),
                restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Warning,
                outputTemplate: "{NewLine}[{Timestamp:HH:mm:ss} {Level:u3}]{NewLine}MESSAGE:{Message:lj}{NewLine}EXCEPTION:{Exception}{NewLine}",
                fileSizeLimitBytes: 1L * 1024 * 1024 * 1024,
                rollingInterval: RollingInterval.Day,
                encoding: Encoding.UTF8
            )
            .CreateLogger();

        builder.Services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(logger, true));
        #endregion

        builder.Services.Configure<JsonOptions>(options =>
        {
            options.SerializerOptions.PropertyNameCaseInsensitive = true;
            options.SerializerOptions.PropertyNamingPolicy = null;
        });

        builder.Services.Configure<CookiePolicyOptions>(options =>
        {
            options.CheckConsentNeeded = context => true;
            options.MinimumSameSitePolicy = SameSiteMode.None;
        });

        builder.Services.RegisterCore(builder.Configuration);
        builder.Services.RegisterData(builder.Configuration);

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = builder.Environment.IsProduction();
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = builder.Configuration.GetValue<string>("ApplicationConfig:Issuer"),
                ValidAudience = builder.Configuration.GetValue<string>("ApplicationConfig:Audience"),
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                    {
                        context.Response.Headers.Append("Token-Expired", "true");
                    }
                    return Task.CompletedTask;
                }
            };
        });

        builder.Services.AddAuthorization();
        builder.Services.AddAntiforgery(options =>
        {
            options.SuppressXFrameOptionsHeader = true;
        });

        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<AuthorizeFilter>();
        }).AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });

        builder.Services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        }).AddMvc().AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi(options =>
        {
            var scheme = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Name = JwtBearerDefaults.AuthenticationScheme,
                Scheme = JwtBearerDefaults.AuthenticationScheme,
                In = ParameterLocation.Header,
                Description = "JWT Authorization header using the Bearer scheme (Example: 'Bearer 12345abcdef')",
                BearerFormat = "JWT",
                Reference = new()
                {
                    Id = JwtBearerDefaults.AuthenticationScheme,
                    Type = ReferenceType.SecurityScheme
                }
            };

            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Info ??= new();
                document.Info.Title = "Radsoft DPLK Front";

                document.Components ??= new();
                document.Components.SecuritySchemes.Add(JwtBearerDefaults.AuthenticationScheme, scheme);
                return Task.CompletedTask;
            });

            options.AddOperationTransformer((operation, context, cancellationToken) =>
            {
                if (context.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>().Any())
                {
                    operation.Security = [new() { [scheme] = [] }];
                }
                return Task.CompletedTask;
            });

            options.AddSchemaTransformer((schema, context, cancellationToken) =>
            {
                if (context.JsonTypeInfo.Type == typeof(decimal))
                    schema.Format = "decimal";

                return Task.CompletedTask;
            });
        });

        builder.Services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(builder.Configuration.GetValue<string>("HangFire:Connection"), new Hangfire.SqlServer.SqlServerStorageOptions
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                DisableGlobalLocks = true
            })
            .UseSerializerSettings(new Newtonsoft.Json.JsonSerializerSettings
            {
                TypeNameHandling = Newtonsoft.Json.TypeNameHandling.All
            }));

        builder.Services.AddHangfireServer();

        builder.Services.AddCors(options => options
            .AddPolicy(defaultCorsPolicyName, policy => policy
                .WithOrigins(builder.Configuration.GetValue<string>("AllowedHosts").Split(",", StringSplitOptions.RemoveEmptyEntries).ToArray())
                .AllowAnyHeader()
                .AllowAnyMethod()));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options => options
                .WithTitle("Radsoft DPLK Front")
                .WithTheme(ScalarTheme.BluePlanet)
                .AddPreferredSecuritySchemes(JwtBearerDefaults.AuthenticationScheme));
        }

        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en-US"),
            SupportedCultures =
            [
                new CultureInfo("en-US")
            ],
            SupportedUICultures =
            [
                new CultureInfo("en-US")
            ]
        });

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors(defaultCorsPolicyName);
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseCookiePolicy();
        app.UseHangfireDashboard($"/{builder.Configuration.GetValue<string>("HangFire:URL")}", new DashboardOptions
        {
            DashboardTitle = "JOB",
            Authorization = [
                new HangfireCustomBasicAuthenticationFilter
                {
                    User = builder.Configuration.GetValue<string>("HangFire:UserName"),
                    Pass = builder.Configuration.GetValue<string>("HangFire:Password")
                }
            ],
            IgnoreAntiforgeryToken = true,
            DisplayStorageConnectionString = false
        });
        
        app.MapControllers();

        app.Lifetime.ApplicationStarted.Register(() =>
        {
            using var scope = app.Services.CreateScope();
            var jobs = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
            jobs.AddOrUpdate<ISchedulingService>(
                recurringJobId: "daily-sync-all-at-01",
                queue: "default",
                methodCall: fnc => fnc.SyncFund(),
                cronExpression: Cron.Daily(syncHour),
                options: new RecurringJobOptions
                {
                    TimeZone = Core.Helpers.TimeZone.GetWIB()
                }
            );
        });

        app.Run();
    }
}
