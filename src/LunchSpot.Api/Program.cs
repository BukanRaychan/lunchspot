using System.Text;
using Ardalis.ListStartupServices;
using LunchSpot.Infrastructure;
using LunchSpot.Infrastructure.Data;
using LunchSpot.Api.Hubs;
using LunchSpot.Api.Middleware;
using LunchSpot.Core.Interfaces;
using LunchSpot.Core.Interfaces.HubClients;
using LunchSpot.Core.Interfaces.Services;
using LunchSpot.Core.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;

using Serilog;
using Serilog.Extensions.Logging;
using ILogger = Serilog.ILogger;
using LunchSpot.Core.Auth;
using LunchSpot.Application;
using Microsoft.OpenApi.Models;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Api.Broadcasters;

ILogger logger = Log.Logger = new LoggerConfiguration()
  .Enrich.FromLogContext()
  .WriteTo.Console()
  .CreateLogger();

logger.Information("Starting web host");

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((_, config) => config.ReadFrom.Configuration(builder.Configuration));
ILogger<Program> microsoftLogger = new SerilogLoggerFactory(logger)
    .CreateLogger<Program>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
 {
  c.SwaggerDoc("v1", new OpenApiInfo
  {
    Title = "LunchSpot API",
    Version = "v1",
    Description = "A comprehensive LunchSpot Management API with authentication and CRUD operations"
  });

  c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
  {
    Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
    Name = "Authorization",
    In = ParameterLocation.Header,
    Type = SecuritySchemeType.ApiKey,
    Scheme = "Bearer"
  });

  c.AddSecurityRequirement(new OpenApiSecurityRequirement
  {
      {
          new OpenApiSecurityScheme
          {
              Reference = new OpenApiReference
              {
                  Type = ReferenceType.SecurityScheme,
                  Id = "Bearer"
              },
              Scheme = "oauth2",
              Name = "Bearer",
              In = ParameterLocation.Header
          },
          new List<string>()
      }
  });
});

builder.Services.AddSignalR();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddInfrastructureServices(builder.Configuration, microsoftLogger);
builder.Services.AddApplicationServices();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(typeof(ApplicationServiceExtensions).Assembly); 

builder.Services.Configure<ApiBehaviorOptions>(options =>             
{                                                  
  options.InvalidModelStateResponseFactory = context =>
  {
    var fieldErrors = context.ModelState
      .Where(e => e.Value?.Errors.Count > 0)
      .ToDictionary(
        e => e.Key,
        e => e.Value!.Errors.Select(x => x.ErrorMessage).ToList());

    var response = ApiResponseDto<object>.ErrorResult("Validation failed", fieldErrors);
    
    return new BadRequestObjectResult(response);   
  };                                               
});            

builder.Services.AddScoped<IDetectionClient>(sp =>
  sp.GetRequiredService<IHubContext<DetectionHub, IDetectionClient>>().Clients.All);
builder.Services.AddScoped<ITableStatusBroadcaster, TableStatusBroadcaster>();

builder.Services.AddCors(options =>     
{                                       
  options.AddPolicy("AllowAll", policy =>                                        
  {                                   
    policy.SetIsOriginAllowed(_ => true)         
      .AllowAnyHeader()         
      .AllowAnyMethod()
      .AllowCredentials();        
  });                                 
}); 

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

builder.Services
  .AddAuthentication(options =>
  {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
  })
  .AddJwtBearer(options =>
  {
    options.TokenValidationParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateLifetime = true,
      ValidateIssuerSigningKey = true,
      ValidIssuer = jwtOptions.Issuer,
      ValidAudience = jwtOptions.Audience,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key))
    };
  });

builder.Services.AddAuthorization();

if (builder.Environment.IsDevelopment())
{
  AddShowAllServicesSupport();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
  app.UseDeveloperExceptionPage();
  app.UseShowAllServicesMiddleware();   
  SeedDatabase(app);
}
else
{
  app.UseHsts();
}

app.UseExceptionHandler(); 

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();
app.MapHub<DetectionHub>("/detectionHub");

app.Run();
return;

static void SeedDatabase(WebApplication app)
{
  using var scope = app.Services.CreateScope();
  var services = scope.ServiceProvider;

  try
  {
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();

    bool seedDemoData = app.Configuration.GetValue("SeedDemoData", true);
    SeedData.Initialize(services, seedDemoData);

    IYoloSettingRepository yoloSettingRepository = services.GetRequiredService<IYoloSettingRepository>();
    IYoloSettingCache yoloSettingCache = services.GetRequiredService<IYoloSettingCache>();
    YoloSetting yoloSetting = yoloSettingRepository.GetSettingAsync().GetAwaiter().GetResult();
    yoloSettingCache.Set(yoloSetting);
  }
  catch (Exception ex)
  {
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred seeding the DB. {exceptionMessage}", ex.Message);
  }
}


void AddShowAllServicesSupport()
{
  builder.Services.Configure<ServiceConfig>(config =>
  {
    config.Services = [..builder.Services];
    
    config.Path = "/listservices";
  });
}

