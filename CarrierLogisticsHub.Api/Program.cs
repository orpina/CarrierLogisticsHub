using CarrierLogisticsHub.Application.Authentication.Services;
using CarrierLogisticsHub.Application.Common.Behaviors;
using CarrierLogisticsHub.Application.Common.Interfaces;
using CarrierLogisticsHub.Application.Common.Mappings;
using CarrierLogisticsHub.Domain.Repositories;
using CarrierLogisticsHub.Domain.Services;
using CarrierLogisticsHub.Infrastructure.Authentication;
using CarrierLogisticsHub.Infrastructure.Data;
using CarrierLogisticsHub.Infrastructure.Http;
using CarrierLogisticsHub.Infrastructure.Repositories;
using CarrierLogisticsHub.Infrastructure.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

AddAuthentication();

AddDatabase();

AddRepositories();

AddApplicationServices();

AddInfrastructureServices();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(setup =>
{
    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        BearerFormat = "JWT",
        Name = "JWT Authentication",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        Description = "Put **_ONLY_** your JWT Bearer token in the textbox below!",

        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    setup.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);

    setup.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        setup.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy => policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Carrier Logistics Hub API v1");
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAngularApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

void AddDatabase()
{
    // Use In-Memory Database for development/testing
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseInMemoryDatabase("CarrierLogisticsHubDb"));
}

void AddRepositories()
{
    builder.Services.AddScoped<ICarrierRepository, CarrierRepository>();
    builder.Services.AddScoped<IShipmentQuoteRepository, ShipmentQuoteRepository>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
}

void AddApplicationServices()
{
    var applicationAssembly = Assembly.Load("CarrierLogisticsHub.Application");

    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));

    builder.Services.AddAutoMapper(configAction =>
    {
        configAction.AddProfile<MappingProfile>();
    }, typeof(Program).Assembly);

    builder.Services.AddValidatorsFromAssembly(applicationAssembly);

    builder.Services.AddScoped<QuotePriceCalculator>();

    // Register pipeline behaviors
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
}

void AddInfrastructureServices()
{
    builder.Services.AddMemoryCache();

    // Register DelegatingHandler for HTTP logging and correlation
    builder.Services.AddTransient<LoggingDelegatingHandler>();

    // Named client to match IHttpClientFactory requirement
    builder.Services.AddHttpClient<IZipCodeValidationService, ZipCodeValidationService>(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(10);
    })
    .AddHttpMessageHandler<LoggingDelegatingHandler>();

    builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
    builder.Services.AddHttpContextAccessor();

    builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
    builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
}

void AddAuthentication()
{
    string issuer = builder.Configuration.GetSection("Jwt:Issuer").Get<string>()!;
    string key = builder.Configuration.GetSection("Jwt:Key").Get<string>()!;

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
     .AddJwtBearer(options =>
     {
         options.TokenValidationParameters = new TokenValidationParameters
         {
             ValidateIssuer = true,
             ValidateAudience = true,
             ValidateLifetime = true,
             ValidateIssuerSigningKey = true,
             ValidIssuer = issuer,
             ValidAudience = issuer,
             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
         };

         options.Events = new JwtBearerEvents
         {
             OnAuthenticationFailed = context =>
             {
                 context.Response.Headers.Append("Invalid-Token", "true");
                 return Task.CompletedTask;
             },
             OnMessageReceived = context =>
             {
                 context.Request.Headers.TryGetValue("Authorization", out var value);
                 if (string.IsNullOrEmpty(value))
                     context.Response.Headers.Append("Invalid-Token", "true");

                 return Task.CompletedTask;
             }
         };
     });
}
