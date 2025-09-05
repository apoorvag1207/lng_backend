using Microsoft.AspNetCore.HttpLogging;
using Microsoft.Extensions.Configuration;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using System.Text;
using Swashbuckle.AspNetCore.SwaggerUI;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using lng_api.Extensions;
using lng_api.Commons;

namespace lng_api
{
    public class Startup
    {
        private readonly string DATABASE_CONNECTION_STRING_NAME = "LnGAppDatabase";

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpLogging(logging =>
            {
                logging.LoggingFields = HttpLoggingFields.All;
                logging.RequestBodyLogLimit = 4096;
                logging.ResponseBodyLogLimit = 4096;
            });

            var connectionString = Configuration.GetConnectionString(DATABASE_CONNECTION_STRING_NAME);
            services.RegisterAppGlobalDBContexts(connectionString);
            services.AddControllersWithViews().AddNewtonsoftJson();

            services.RegisterRepositories();
            services.RegisterServices();
            services.RegisterOData();

            services.AddSession();

            services.Configure<EmailConfig>(Configuration.GetSection("EmailConfig"));

            services.Configure<RouteOptions>(options =>
            {
                options.LowercaseUrls = true;
            });

            services.AddSwaggerGen(c =>
            {
                c.CustomSchemaIds(type =>
                   type.ToString()
                );

                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "NewsApp",
                    Description = "News API Application",
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please insert JWT with Bearer into field",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }
                    }
                });
            });

            services.AddCors(options =>
            {
                options.AddPolicy("FMCorsPolicy", builder =>
                {
                    builder
                        .SetIsOriginAllowed(_ => true)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });

            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            })
        .AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            options.SerializerSettings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());

            // NOTE: code below will add the UTC timezone to datetime - however not needed since mostly working with dates
            //options.SerializerSettings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Utc;
            //options.SerializerSettings.DateFormatString = "yyyy'-'MM'-'dd'T'HH':'mm':'ssZ";
        });

            // NOTE: Uncomment for Custom JWT Management
            //var secret = Encoding.ASCII.GetBytes(Configuration["AppSecret"]);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["JWTConfig:Key"])),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = Configuration["JWTConfig:Issuer"],
                    ValidAudience = Configuration["JWTConfig:Audience"],
                    ClockSkew = TimeSpan.Zero,
                };
            });

            services.AddHttpContextAccessor();
            services.AddHttpClient();

            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            var scopeFactory = services
                               .BuildServiceProvider()
                               .GetRequiredService<IServiceScopeFactory>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsEnvironment("Local") || env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger(options =>
                {
                    options.RouteTemplate = "swagger/{documentname}/swagger.json";
                });

                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "News App API V1");
                    c.RoutePrefix = "swagger";
                    c.DocExpansion(DocExpansion.None);
                    c.DefaultModelRendering(ModelRendering.Model);
                    c.DefaultModelExpandDepth(1);
                    c.EnableTryItOutByDefault();
                });
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStaticFiles();

            //app.UseHangfireServer();
            app.UseRouting();
            app.UseCors("FMCorsPolicy");

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseHttpLogging();

            app.UseSession();

            app.UseMiddleware<HttpHeadersMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller}/{action=Index}/{id?}");
            });

            // NOTE: Uncomment code for running React Server during development
            //app.UseSpa(spa =>
            //{
            //    spa.Options.SourcePath = "ReactFrontend";
            //    if (env.IsEnvironment("Local") || env.IsDevelopment())
            //    {
            //        spa.UseReactDevelopmentServer(npmScript: "start");
            //    }
            //});
        }

        private String GetSettingsValue(String key)
        {
            if (!String.IsNullOrEmpty(Configuration[key]))
            {
                return Configuration[key];
            }

            if (!String.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
            {
                return Environment.GetEnvironmentVariable(key);
            }

            throw new ArgumentException($"Unable to access environment variable: {key}");
        }
    }
}
