using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using NetHealth.Caching.Proxies.Contracts;
using NetHealth.Client;
using NetHealth.Data.General.Standard;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Contracts;
using NetHealth.Xfit.DocumentViewers.Domain.Interfaces.Repositories;
using NetHealth.Xfit.DocumentViewers.Domain.Models;
using NetHealth.Xfit.DocumentViewers.Infrastructure;
using NetHealth.Xfit.DocumentViewers.Infrastructure.Repositories;
using NetHealth.Xfit.DocumentViewers.Infrastructure.Services;
using StackExchange.Redis;
using System;
using System.Linq;


namespace NetHealth.Xfit.DocumentViewers
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();

            // Configure Razor view engine to use custom view location expander
            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.ViewLocationExpanders.Add(new DocumentViewLocationExpander());
            });

            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v2", new OpenApiInfo { Title = "Document Viewer Service", Version = "v2" });
                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            });

            var config = Configuration.GetSection("DocViewersConfig").Get<DocViewersConfig>();

            services.AddDbContext<IDboContext<DocumentDataContext>, DocumentDataContext>(
              options => options.UseLazyLoadingProxies(true).UseSqlServer(Configuration.GetConnectionString("DbConnection"))
              );

            services.AddDbContext<IDboContext<AuditLoggingDBContext>, AuditLoggingDBContext>(
            options => options.UseLazyLoadingProxies(true).UseSqlServer(Configuration.GetConnectionString("AuditLogConnection"))
            );

            services.AddSingleton(config);

            services.AddAutoMapper(mc =>
            {
                mc.AddProfile(new DocumentMappings());
                mc.AddProfile(new CommonTypeMappings());
                mc.AddProfile(new SupportingTypeMappings());

            });

            //only set this for Local dev
            var localredisConn = Configuration.GetSection("DocViewersConfig").GetValue<string>("LocalRedisConnection");

            services.AddStackExchangeRedisCache(opt =>
            {               
                if (!string.IsNullOrWhiteSpace(localredisConn))
                {
                    opt.Configuration = localredisConn;
                    
                }
                else {
                    var configurationOptions = ConfigurationOptions.Parse($"{config.RedisUrl}");
                    opt.ConfigurationOptions = configurationOptions.ConfigureForAzureWithSystemAssignedManagedIdentityAsync().Result;
                }
           
                opt.InstanceName = config.CacheName;

            });

            services.AddHttpClient("BlobFunctionsClient", client =>
            {
                client.BaseAddress = new Uri(Configuration.GetSection("DocViewersConfig").GetValue<string>("BlobFunctionsUrl"));
            });


            //Caches
            services.AddSingleton<IDistributedCachingProxy<string>, CodeTableCacheProxy>();
            services.AddSingleton<IDistributedCachingProxy<PersonModel>, PersonCacheProxy>();
            services.AddSingleton<IDistributedCachingProxy<TreatmentCycleModel>, TreatmentCycleCacheProxy>();

            //Repositories
            services.AddTransient<IHealthCheckRepository, HealthCheckRepository>();
            services.AddTransient<IDocumentRepository, DocumentRepository>();
            services.AddTransient<IFacilitySettingsInstanceRepository, FaciltiySettingsInstanceRepository>();
            services.AddTransient<IDocumentFacilityOptionsRepository, DocumentFacilityOptionsRepository>();
            services.AddTransient<IMasterDocumentOptionRepository, MasterDocumentRepository>();
            services.AddTransient<IVisitRepository, VisitRepository>();
            services.AddTransient<IFacilityRepository, FacilityRepository>();
            services.AddTransient<IDocumentLibraryRepository, DocumentLibraryRepository>();
            services.AddTransient<IClinicianRepository, ClinicianRepository>();
            services.AddTransient<IDocumentEntityService, XmlDocumentEntityService>();
            services.AddTransient<IDocumentationFacilityViewRepository, DocumentationFacilityViewRepository>();
            services.AddTransient<ICodeTableRepository, CodeTableRepository>();
            services.AddTransient<IElectronicSignatureRepository, ElectronicSignatureRepository>();
            services.AddTransient<IDocumentFacilityLayoutRepository, DocumentFacilityLayoutRepository>();
            services.AddTransient<IFacilityBarCodeRepository, FacilityBarCodeRepository>();
            services.AddTransient<IComponentOfCareInfoRepository, ComponentOfCareInfoRepository>();
            services.AddTransient<ITreatmentCycleRepository, TreatmentCycleRepository>();
            services.AddTransient<IAddendumRepository, AddendumRepository>();
            services.AddTransient<IReDocLegacyClinicalDocumentRepository, ReDocLegacyClinicalDocumentRepository>();
            services.AddTransient<IAuditLoggingRepository, AuditLoggingRepository>();
            services.AddTransient<IPhysicianRepository, PhysicianRepository>();
            services.AddTransient<IHomeHealthCompanyRepository, HomeHealthCompanyRepository>();
            services.AddTransient<ICustomPharmacyRepository, CustomPharmacyRepository>();
            services.AddTransient<IPatientProtectedInformationRepository, PatientProtectedInformationRepository>();
            services.AddTransient<IFacilityEducationAssessmentBarriersToLearningSettingsRepository, FacilityEducationAssessmentBarriersToLearningSettingsRepository>();

            //Services
            services.AddTransient<IDocumentService, DocumentService>();
            services.AddTransient<IDocumentationFacilityViewService, DocumentationFacilityViewService>();
            services.AddTransient<ILogService, LogService>();
            services.AddTransient<IDocumentService,DocumentService>();
            services.AddTransient<IDocumentLibraryService, DocumentLibraryService>();
            services.AddTransient<IFormattingService, FormattingService>();
            services.AddSingleton<IImageService, ImageService>();
            services.AddTransient<IHeaderFooterLayoutService, HeaderFooterLayoutService>();
            services.AddTransient<IBarcodeGeneratorService, BarcodeGeneratorService>();
            services.AddTransient<ICodeTablesService, CodeTablesService>();
            services.AddTransient<ITherapyReportService, TherapyReportService>();
            services.AddTransient<IDocumentationViewService, DocumentationViewService>();
            services.AddTransient<IClinicianService, ClinicianService>();
            services.AddTransient<IReDocLegacyClinicalDocumentService, ReDocLegacyClinicalDocumentService>();
            services.AddTransient<IAuditLoggingService, AuditLoggingService>();
            services.AddTransient<IVisitService, VisitService>();
            services.AddTransient<IPharmacyService, PharmacyService>();
            services.AddTransient<IPatientService, PatientService>();
            services.AddTransient<IFacilityEducationAssessmentBarriersToLearningSettingsService, FacilityEducationAssessmentBarriersToLearningSettingsService>();
            services.AddSingleton<IRestClientHelper, RestClientHelper>();
            services.AddHttpContextAccessor();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            var proxyPath = Configuration.GetValue<string>("ProxyPath");
            // var proxyPath = "/templateservice";// pull this from env like builder.Configuration.GetValue<string>("PROXY_ROUTE") //or whatever other config

            if (!string.IsNullOrEmpty(proxyPath))
            {
                app.Use((context, next) =>
                {
                    //for FD this is static, in localhost via ngnix must add this header in the ngnix conf.
                    //You can use config here any other header I call proxy marker, so the app knows is behind proxy,
                    //because you don't want to add to PathBase when loading from origin location of https://appX.domain.com
                    //if (context.Request.Headers.Any(x => x.Key == "X-Azure-FDID"))
                    // {
                    context.Request.PathBase = new PathString(proxyPath);
                    // }
                    return next(context);
                });
            }

            if (!env.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("swagger/v2/swagger.json", "Document Viewer Service");
                    c.RoutePrefix = string.Empty;
                });
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UsePathBase("/NetHealth.Xfit.DocumentViewers/NetHealth.Xfit.DocumentViewers/");

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Document}/{action=Index}/{id?}");
            });

        }
    }
}
