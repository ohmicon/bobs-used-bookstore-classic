
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllersWithViews();

            // Configure connection strings
            builder.Services.AddScoped<SqlConnection>(provider =>
            {
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection") ??
                    "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";
                return new SqlConnection(connectionString);
            });

            // Configure app settings
            builder.Services.Configure<Dictionary<string, string>>(options =>
            {
                options["ClientValidationEnabled"] = builder.Configuration["ClientValidationEnabled"] ?? "true";
                options["Environment"] = builder.Configuration["Environment"] ?? "Development";
                options["Services/Authentication"] = builder.Configuration["Services/Authentication"] ?? "local";
                options["Services/Database"] = builder.Configuration["Services/Database"] ?? "local";
                options["Services/FileService"] = builder.Configuration["Services/FileService"] ?? "local";
                options["Services/ImageValidationService"] = builder.Configuration["Services/ImageValidationService"] ?? "local";
                options["Services/LoggingService"] = builder.Configuration["Services/LoggingService"] ?? "local";
                options["Authentication/Cognito/LocalClientId"] = builder.Configuration["Authentication/Cognito/LocalClientId"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']";
                options["Authentication/Cognito/AppRunnerClientId"] = builder.Configuration["Authentication/Cognito/AppRunnerClientId"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']";
                options["Authentication/Cognito/MetadataAddress"] = builder.Configuration["Authentication/Cognito/MetadataAddress"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']";
                options["Authentication/Cognito/CognitoDomain"] = builder.Configuration["Authentication/Cognito/CognitoDomain"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']";
                options["Files/BucketName"] = builder.Configuration["Files/BucketName"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/FileService == 'aws']";
                options["Files/CloudFrontDomain"] = builder.Configuration["Files/CloudFrontDomain"] ?? "[Retrieved from AWS Systems Manager Parameter Store when Services/FileService == 'aws']";
            });

            // Add logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage();
            }

            // Global error handling middleware
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An unhandled exception occurred");
                    throw;
                }
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Configure routes (equivalent to RouteConfig.RegisterRoutes)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register areas (equivalent to AreaRegistration.RegisterAllAreas)
            app.MapAreaControllerRoute(
                name: "areas",
                areaName: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
