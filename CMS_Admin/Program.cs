using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services;
using CMS_Admin.BAL.Services.FitGraph;
using CMS_Admin.BAL.Services.FitGraph.Providers;
using CMS_Admin.Hubs;
using CMS_Admin.BAL.Services.RAG;
using CMS_Admin.DAL;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.MultiTenancy.Context;
using CMS_Admin.MultiTenancy.Factories;
using CMS_Admin.MultiTenancy.Middleware;
using CMS_Admin.MultiTenancy.Services;

namespace CMS_Admin
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Configure Notepad File Logging Service
            var logPath = builder.Configuration.GetValue<string>("LoggingSettings:LogDirectory") 
                          ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            var fileLogger = new FileLoggerService(logPath);
            builder.Services.AddSingleton<IFileLoggerService>(fileLogger);

            fileLogger.LogInformation("ASP.NET Core Web API starting up...", "ApplicationStart");

            // 2. Multi-Tenant Infrastructure & Database Dependencies
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ITenantContextAccessor, TenantContextAccessor>();
            builder.Services.AddSingleton<IMasterDbConnectionFactory, MasterDbConnectionFactory>();
            builder.Services.AddScoped<ITenantResolutionService, TenantResolutionService>();
            builder.Services.AddScoped<ITenantProvisioningService, TenantProvisioningService>();
            builder.Services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
            builder.Services.AddScoped<IAuthDal, AuthDal>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ICustomerAuthDal, CustomerAuthDal>();
            builder.Services.AddScoped<ICustomerAuthService, CustomerAuthService>();
            builder.Services.AddScoped<IFitGraphCatalogueDal, FitGraphCatalogueDal>();
            builder.Services.AddScoped<IFitGraphCatalogueService, FitGraphCatalogueService>();
            builder.Services.AddScoped<ICompatibilityDal, CompatibilityDal>();
            builder.Services.AddScoped<ICompatibilityService, CompatibilityService>();
            builder.Services.AddScoped<IMyProductsDal, MyProductsDal>();
            builder.Services.AddHttpClient<IMyProductsService, MyProductsService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(15);
            });
            builder.Services.AddScoped<IPaymentDal, PaymentDal>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IFitGraphAdminDal, FitGraphAdminDal>();
            builder.Services.AddScoped<IFitGraphAdminService, FitGraphAdminService>();
            builder.Services.AddScoped<IFitGraphAIDal, FitGraphAIDal>();
            builder.Services.AddHttpClient<IFitGraphAIService, FitGraphAIService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(15);
            });

            // FitGraph Address Management, 10-Min Express Delivery & Live Order Tracking
            builder.Services.AddMemoryCache();
            builder.Services.AddSignalR();
            builder.Services.AddScoped<IDeliveryDal, DeliveryDal>();
            builder.Services.AddHttpClient<IAddressParserProvider, OllamaAddressParserProvider>();
            builder.Services.AddHttpClient<IGeocodingProvider, NominatimGeocodingProvider>();
            builder.Services.AddHttpClient<IRoutingProvider, OsrmRoutingProvider>();
            builder.Services.AddHttpClient<IAddressService, AddressService>();
            builder.Services.AddScoped<IExpressDeliveryService, ExpressDeliveryService>();
            builder.Services.AddScoped<IDeliveryRealtimeNotifier, DeliveryRealtimeNotifier>();
            builder.Services.AddScoped<IDeliveryTrackingService, DeliveryTrackingService>();
            builder.Services.AddSingleton<IDemoTrackingSimulatorService, DemoTrackingSimulatorService>();
            builder.Services.AddScoped<IUserDal, UserDal>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IRoleDal, RoleDal>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<IBannerDal, BannerDal>();
            builder.Services.AddScoped<IBannerService, BannerService>();
            builder.Services.AddScoped<IEventDal, EventDal>();
            builder.Services.AddScoped<IEventService, EventService>();
            builder.Services.AddScoped<INewsDal, NewsDal>();
            builder.Services.AddScoped<INewsService, NewsService>();
            builder.Services.AddScoped<IPageDal, PageDal>();
            builder.Services.AddScoped<IPageService, PageService>();
            builder.Services.AddScoped<IAlbumDal, AlbumDal>();
            builder.Services.AddScoped<IAlbumService, AlbumService>();
            builder.Services.AddScoped<IMediaDal, MediaDal>();
            builder.Services.AddScoped<IMediaService, MediaService>();
            builder.Services.AddScoped<ICategoryDal, CategoryDal>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IDirectoryDal, DirectoryDal>();
            builder.Services.AddScoped<IDirectoryService, DirectoryService>();
            builder.Services.AddScoped<IProductDal, ProductDal>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IEnquiryDal, EnquiryDal>();
            builder.Services.AddScoped<IEnquiryService, EnquiryService>();
            builder.Services.AddScoped<IDashboardDal, DashboardDal>();
            builder.Services.AddScoped<IDashboardService, DashboardService>();
            builder.Services.AddScoped<IPublicPortalDal, PublicPortalDal>();
            builder.Services.AddScoped<IPublicPortalService, PublicPortalService>();
            builder.Services.AddSingleton<IImageStorageService, ImageStorageService>();

            // RSS Feed & Syndicated News Services
            builder.Services.AddScoped<IRssDal, RssDal>();
            builder.Services.AddHttpClient<IRssFeedService, RssFeedService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(25);
            });
            builder.Services.AddHostedService<RssBackgroundWorkerService>();

            // RAG & Knowledge Base Configuration & Services (Phases 1 & 2)
            builder.Services.Configure<CMS_Admin.Models.RagSettings>(builder.Configuration.GetSection("RagSettings"));
            builder.Services.AddSingleton<IDocumentChunker, DocumentChunker>();
            builder.Services.AddSingleton<IDocumentTextExtractor, PlainTextExtractor>();
            builder.Services.AddSingleton<IDocumentTextExtractor, PdfTextExtractor>();
            builder.Services.AddSingleton<IDocumentTextExtractor, DocxTextExtractor>();
            builder.Services.AddSingleton<IDocumentTextExtractorFactory, DocumentTextExtractorFactory>();
            builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(60);
            });
            builder.Services.AddScoped<IKnowledgeBaseDal, KnowledgeBaseDal>();
            builder.Services.AddScoped<IKnowledgeBaseService, KnowledgeBaseService>();

            // AI Service Configuration & HTTP Client
            builder.Services.Configure<CMS_Admin.Models.AISettings>(builder.Configuration.GetSection("AISettings"));
            builder.Services.AddHttpClient<IAIService, AIService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(120);
            });

            // 3. Controllers and JSON serialization
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                });

            // 4. Configure CORS for Angular frontend (Admin on 4200/4300, Public Portal, etc.)
            builder.Services.AddCors(options =>
            { 
                options.AddPolicy("AllowAngularApp", policy =>
                {
                    policy
                        .SetIsOriginAllowed(origin => true)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
            // 5. Configure JWT Authentication
            var jwtSecret = builder.Configuration["JwtSettings:Secret"] ?? "DefaultFallbackSecretKeyWithSufficientLength_1234567890";
            var jwtIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "AnandNagarCityPortal";
            var jwtAudience = builder.Configuration["JwtSettings:Audience"] ?? "AnandNagarCityAngularApp";

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = jwtAudience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // 6. Global Exception Middleware logging errors to Notepad
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    fileLogger.LogError($"Unhandled HTTP exception in {context.Request.Method} {context.Request.Path}", ex, "GlobalExceptionMiddleware");
                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        success = false,
                        message = "An unhandled server error occurred. Please check server logs.",
                        statusCode = 500
                    });
                }
            });

            // 7. Auto-initialize default admin on startup if database is empty
            try
            {
                using var scope = app.Services.CreateScope();
                var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
                authService.InitializeDefaultAdminIfEmpty();
            }
            catch (Exception ex)
            {
                fileLogger.LogError("Could not initialize default admin during startup. Check DB connection.", ex, "AppStartup");
            }

            app.UseCors("AllowAngularApp");

            // Static files configuration to ensure /uploads is properly served from disk
            var binUploads = Path.Combine(AppContext.BaseDirectory, "wwwroot", "uploads");
            if (!Directory.Exists(binUploads))
            {
                Directory.CreateDirectory(binUploads);
            }

            var projectUploads = Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "uploads");
            if (!Directory.Exists(projectUploads))
            {
                Directory.CreateDirectory(projectUploads);
            }

            app.UseStaticFiles(); // Default wwwroot

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(binUploads),
                RequestPath = "/uploads"
            });

            if (!string.Equals(projectUploads, binUploads, StringComparison.OrdinalIgnoreCase))
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(projectUploads),
                    RequestPath = "/uploads"
                });
            }

            var projectMedia = Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "media");
            if (!Directory.Exists(projectMedia))
            {
                Directory.CreateDirectory(projectMedia);
            }
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(projectMedia),
                RequestPath = "/media"
            });

            // Multi-Tenant Context Resolution (Resolves Tenant DB dynamically per request)
            app.UseMiddleware<TenantResolutionMiddleware>();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();
            app.MapHub<DeliveryTrackingHub>("/hubs/delivery-tracking");

            fileLogger.LogInformation("API pipeline configured without Swagger. Ready for requests.", "ApplicationReady");

            app.Run();
        }
    }
}

