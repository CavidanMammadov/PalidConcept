using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PalidArt.Admin.API;
using PalidArt.Admin.API.Extensions;
using PalidArt.Admin.API.Middlewares;
using PalidArt.Admin.BL;
using PalidArt.Admin.Core.Entities.Common;
using PalidArt.Admin.Core.Entities.Identity;
using PalidArt.Admin.Core.Interceptors;
using PalidArt.Admin.DAL.Context;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var _corsAllowAny = "allowAnyPolicy";

builder.Services.AddCors(options =>
{
    options.AddPolicy(_corsAllowAny, policy =>
    {
        // SignalR (negotiate) credentials tələb edir, AllowAnyOrigin ilə uyğun deyil.
        // Production-da SetIsOriginAllowed əvəzinə WithOrigins("https://admin-domain") istifadə edin.
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSignalR();

// 1. Interseptoru Scoped olaraq qeydiyyata alın
builder.Services.AddScoped<AuditableEntitySaveChangesInterceptor>();

// 2. DbContext-ə Interseptoru əlavə edin
builder.Services.AddDbContext<PalidArtDbContext>((serviceProvider, options) =>
{
    var interceptor = serviceProvider.GetRequiredService<AuditableEntitySaveChangesInterceptor>();

    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
        })
    .AddInterceptors(interceptor); 
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddServices();
builder.Services.AddFluentValidation();
builder.Services.AddJwt(builder.Configuration);

// Standart olaraq bütün endpoint-lər token tələb edir; açıq olanlar [AllowAnonymous] ilə işarələnir
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.Configure<CloudinarySettings>(
    builder.Configuration.GetSection("CloudinarySettings"));

builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("Smtp"));

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PalidArt.Admin API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste only JWT token"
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

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.UseMiddleware<ExceptionHandlingMiddleware>();

//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors(_corsAllowAny);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapGet("/", () => Results.Ok(new
{
    Message = "PalidArt Admin API is running",
    Environment = app.Environment.EnvironmentName,
    Time = DateTime.UtcNow
})).AllowAnonymous();

app.MapControllers();
app.MapHub<PalidArt.Admin.API.Hubs.NotificationHub>("/hubs/notifications");

app.Run();
