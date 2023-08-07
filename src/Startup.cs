using Microsoft.EntityFrameworkCore;
using Codex.Infrastructure.Databases;
using Codex.Services;
using Codex.Workers;
using System.Net.Http.Headers;
using System.Net;
using System.Reflection;
using Codex.Handlers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace Codex;

/// <summary>
/// Represents the startup class for the application.
/// </summary>
public class Startup
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Startup"/> class.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public Startup(IConfiguration configuration)
    {
        // Initialization logic, if any.
    }

    /// <summary>
    /// Gets the application configuration.
    /// </summary>
    /// <remarks>
    /// The application configuration contains key-value pairs of settings
    /// used throughout the application. It is typically populated from various
    /// sources such as appsettings.json, environment variables, command-line arguments, etc.
    /// </remarks>
    public IConfiguration Configuration { get; }

    /// <summary>
    /// Configures the application services.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <remarks>
    /// This method is used to configure the application services. It is called during the application startup,
    /// and here you can register various services, dependencies, and options with the dependency injection container.
    /// </remarks>
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddHealthChecks();
        services.AddAuthorization();
        services.AddRouting(options => options.LowercaseUrls = true);
        services.AddAutoMapper(typeof(Startup));

        ConfigureAuthentication(services);
        ConfigureSwagger(services);
        ConfigureDatabaseContext(services);
        ConfigureAppServices(services);

    }

    private void ConfigureAppServices(IServiceCollection services)
    {
        services.AddHttpClient<IMarketService, MarketService>(client =>
        {
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip")); // Add other encoding types if needed
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:91.0) Gecko/20100101 Firefox/91.0");
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
        });

        services.AddScoped<IUpdateProductsService, UpdateProductsService>()
                .AddHostedService<UpdateProductsWorker>();
    }



    /// <summary>
    /// Configures the application pipeline.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <param name="env">The web host environment.</param>
    /// <remarks>
    /// This method is used to configure the application request pipeline. It is called during the application startup,
    /// and here you can specify how the application should handle incoming HTTP requests and responses.
    /// </remarks>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Use developer exception page if running in development environment.
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(_ =>
            {
                _.SwaggerEndpoint("/swagger/v1/swagger.json", "Codex API v1");
                _.DocExpansion(DocExpansion.List);
                _.EnableDeepLinking();

                _.OAuthClientId("codex");
                _.OAuthAppName("Swagger");
            });
        }

        // Use routing middleware.
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseHealthChecks("/healthcheck");

        // Use endpoint middleware to handle incoming requests.
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }

    private void ConfigureDatabaseContext(IServiceCollection services)
    {
        // Configure the application's services, including the database context.
        var connectionstring = Environment.GetEnvironmentVariable("CONNECTION_STRING")?.Replace("\"", "");
        if (string.IsNullOrEmpty(connectionstring))
            throw new InvalidOperationException("CONNECTION_STRING environment variable not found");

        // Register the DataContext with Npgsql as the PostgreSQL provider.
        services.AddDbContext<DataContext>(
            options => options.UseNpgsql(connectionstring)
                              .UseSnakeCaseNamingConvention()
                              .EnableSensitiveDataLogging());
    }

    private void ConfigureSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(_ =>
        {
            var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            _.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

            _.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Enter 'Bearer {token}' here",
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },

            });
            // Include the SecurityRequirement for Bearer authentication
            _.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] { } // Add your scopes here if needed
                }
            });
        });
    }
    private void ConfigureAuthentication(IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var authUrl = Environment.GetEnvironmentVariable("AUTH_URL")?.Replace("\"", "");
                options.Authority = authUrl;
                options.Audience = "codex";
                options.RequireHttpsMetadata = false; // For testing, set to true in production
            });
    }
}