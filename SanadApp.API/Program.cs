using AutoMapper;
using FirebaseAdmin;
using FluentValidation;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2;
using Khazen.Application.Common.Interfaces.Authentication;
using Khazen.Domain.Entities.UsersModule;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Sanad.BLL;
using Sanad.BLL.Interfaces;
using Sanad.BLL.Services;
using Sanad.Core.DTOs;
using Sanad.Core.Validators;
using Sanad.DAL.Context;
using Sanad.DAL.Repository.Implementations;
using Sanad.DAL.Repository.Interfaces;
using Sanad.DAL.Services;
using Sanad.Shared.Configurations;
using System.Net;
using System.Text;


namespace SanadApp.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // ===================== TLS =====================
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var builder = WebApplication.CreateBuilder(args);

            // ===================== Google Cloud Credentials (FIXED) =====================
            var credentialPath = Path.Combine(
                builder.Environment.ContentRootPath,
                builder.Configuration["GoogleSpeech:CredentialPath"]!
            );

            if (File.Exists(credentialPath))
            {
                Environment.SetEnvironmentVariable(
                    "GOOGLE_APPLICATION_CREDENTIALS",
                    credentialPath
                );
            }
            else
            {
                Console.WriteLine($"Google credential file not found at: {credentialPath}");
            }

            // Needed for building baseUrl from Request in services
            builder.Services.AddHttpContextAccessor();

            // ===================== Database =====================
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.Configure<JWTConfigurations>(builder.Configuration.GetSection("JWT"));
            var jwt = builder.Configuration.GetSection("JWT").Get<JWTConfigurations>();

            // ===================== Identity =====================
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // ===================== Services =====================
            builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<INumberService, NumberService>();
            builder.Services.AddScoped<IWordService, WordService>();
            builder.Services.AddScoped<ILetterService, LetterService>();
            builder.Services.AddScoped<ISpeechService, SpeechService>();
            builder.Services.AddScoped<ITextToSpeechService, TextToSpeechService>();
            builder.Services.AddScoped<IVideoRepository, VideoRepository>();
            builder.Services.AddScoped<VideoService>();
            builder.Services.AddScoped<IPostRepository, PostRepository>();
            builder.Services.AddScoped<IPostService, PostService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();

            builder.Services.AddScoped<IMedicineService, MedicineService>();

            // ===================== Forwarded Headers =====================
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor |
                    ForwardedHeaders.XForwardedProto |
                    ForwardedHeaders.XForwardedHost;

                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
                options.ForwardLimit = null;
            });

            // ===================== Authentication =====================
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.SaveToken = true;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt!.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    Description = "Bearer {token}"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                        Array.Empty<string>()
                    }
                });
            });

            // ===================== CORS =====================
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod());
            });

            //===============Firebase Initialization==========================
            var firebasePath = Path.Combine(
                                    builder.Environment.ContentRootPath,
                                    "Firebase",
                                    "sanad-99d2f-firebase-adminsdk-fbsvc-4ae710ff2e.json");

            Console.WriteLine($"Firebase Path: {firebasePath}");

            Console.WriteLine($"File Exists: {File.Exists(firebasePath)}");

            try
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile(firebasePath)
                });
                Console.WriteLine(FirebaseApp.DefaultInstance.Name);

                Console.WriteLine("Firebase Initialized Successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Firebase Error: {ex.Message}");
            }

            //=====================Ai================================
            builder.Services.Configure<AiSettings>(
            builder.Configuration.GetSection("AiSettings"));

            builder.Services.AddScoped<VideoMetadataService>();

            builder.Services.AddScoped<VideoProcessingService>();

            builder.Services.AddHttpClient<
                IAiTranslationService,
                AiTranslationService>(client =>
                {
                    client.BaseAddress =
            new Uri(
                builder.Configuration["AiSettings:BaseUrl"]!);

                    client.Timeout =
            TimeSpan.FromSeconds(
                int.Parse(
                    builder.Configuration[
                        "AiSettings:TimeoutSeconds"]!));
                });
            //=============================================================
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseDeveloperExceptionPage();
            }

            app.UseForwardedHeaders();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseCors();
            app.MapControllers();

            app.Run();
        }
    }
}

