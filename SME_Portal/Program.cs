using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NLog.Extensions.Logging;
using SME_Portal.Data;
using SME_Portal.Helpers;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using SME_Portal.Seeds;
using SME_Portal.Services;
using System.Text;

namespace SME_Portal
{
    public class Program
    {
        public static async Task Main(string[] args)
        {

           /* var errors = MemberSheetValidator.Validate(@"G:\SME_Portal\data\members.xlsx");

            foreach (var e in errors)
                Console.WriteLine($"Row {e.Row} | {e.Column}: {e.Message}");*/
            var builder = WebApplication.CreateBuilder(args);

            

            #region Encryption

            string inputPath = Path.Combine(builder.Environment.ContentRootPath, "appsettings.json");
            string outputPath = Path.Combine(builder.Environment.ContentRootPath, "appsettingsEncrypted.json");
            bool exists = File.Exists(outputPath);
            if (!exists)
            {
                var result = await DataProtectionService.EncryptAppsettings(inputPath, outputPath);
                if (!result)
                {
                    return;
                }
            }

            var decryptedJson = await DataProtectionService.DecryptToJsonObjectAsync(outputPath);

            var configBuilder = new ConfigurationBuilder();
            // Clear default sources (we don't want plain appsettings.json)
            configBuilder.Sources.Clear();

            // Add the decrypted JSON as the main source
            configBuilder.AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(decryptedJson.ToString())));

            // Optional: still allow environment variables & command line to override
            configBuilder.AddEnvironmentVariables();
            configBuilder.AddCommandLine(args);

            IConfiguration config = configBuilder.Build();

            // THIS IS THE CORRECT WAY - DO NOT TOUCH builder.Configuration directly
            builder.Host.ConfigureAppConfiguration((hostingContext, config) =>
            {
                // Clear all default sources (appsettings.json, environment, etc.)
                config.Sources.Clear();

                // Add the decrypted JSON as the main configuration source
                config.AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(decryptedJson.ToString())));

                // Optional: still allow environment variables to override
                config.AddEnvironmentVariables();
                config.AddCommandLine(args);
            });

            #endregion




            // Add services to the container.
            builder.Services.AddControllers();
            // Swagger
            builder.Services.AddSwaggerGen(options =>
            {
                options.CustomSchemaIds(type => type.ToString()); // To Prevent SchemaId Dublication If there is model and enum has the same name 

            });
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            //builder.Services.AddSingleton<ITokenBlacklistService, TokenBlacklistService>();
            /*builder.Services.AddAutoMapper(config =>
            {
                // You can add custom configuration here if needed
            }, typeof(Program).Assembly);*/


            builder.Services.AddCors(
            options =>
            {
                options.AddPolicy(
                    "AllowCors",
                    builder =>
                    {
                        builder.AllowAnyOrigin().SetPreflightMaxAge(TimeSpan.FromDays(7)).WithMethods(
                            HttpMethod.Get.Method,
                            HttpMethod.Put.Method,
                            HttpMethod.Post.Method,
                            HttpMethod.Delete.Method).AllowAnyHeader().WithExposedHeaders("CustomHeader");
                    });
            });

            builder.Services.AddMemoryCache();

            // Register Custom Dynamic Policy Provider
            //builder.Services.AddSingleton<IAuthorizationPolicyProvider, DynamicPermissionPolicyProvider>();

            // === JWT Authentication (This was missing!) ===
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = false;
                options.RequireHttpsMetadata = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                    ValidAudience = builder.Configuration["JWT:ValidAudience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"]!)),
                    ClockSkew = TimeSpan.Zero

                };

                /*
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var tokenBlacklistService = context.HttpContext.RequestServices
                            .GetRequiredService<ITokenBlacklistService>();
                        //  var a = context.SecurityToken.ToString();
                        if (context.SecurityToken is JsonWebToken jsonWebToken)
                        {
                            string rawToken = jsonWebToken.EncodedToken;

                            if (await tokenBlacklistService.IsTokenBlacklistedAsync(rawToken))
                            {
                                context.Fail("Token has been revoked. Please login again.");
                                
                                var response = context.HttpContext.Response;
                                response.StatusCode = StatusCodes.Status401Unauthorized;
                                response.ContentType = "application/json";

                                var errorResponse = new
                                {
                                    error = "invalid_token",
                                    error_description = "Token has been revoked. Please login again."
                                };

                                await response.WriteAsJsonAsync(errorResponse);

                                // Important: Stop further processing
                                //return;
                            }
                        }

                    }
                };*/

            }
                
            );
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            builder.Services.AddNLog();


            builder.Services.AddAuthorization();
            builder.Services.AddSingleton<IAuthorizationPolicyProvider, DynamicPermissionPolicyProvider>();
            builder.Services.AddSingleton<IAuthorizationHandler, PermissionHandler>();
            builder.Services.AddMemoryCache();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseCors("AllowCors");
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "SME_Portal");
                c.RoutePrefix = string.Empty; // Swagger at root
            });
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            // await RegisterPermissionPolicies(app);
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<ApplicationDbContext>();
                    context.Database.Migrate();
                    await SeedData.RunAll(services);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, " An error occurred while migrating or seeding the database.");
                }
            }
            app.Run();
        }
    }


}
