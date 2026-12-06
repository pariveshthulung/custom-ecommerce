using System.Text;
using Ecommerce.Api.DependencyResolution;
using Ecommerce.Shared.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "Ecommerce.Api", Version = "v1" });
    option.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Please enter a valid token",
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer"
        }
    );
    option.AddSecurityRequirement(
        new OpenApiSecurityRequirement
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
        }
    );
});
builder.Services.AddProblemDetails();
var assembly = typeof(Program).Assembly;

builder
    .Services.AddEcommerce(builder.Environment, builder.Configuration)
    .AddMediatR(_ => _.RegisterServicesFromAssemblies(assembly))
    .AddAutoMapper(assembly);

// builder
//     .Services.AddOpenTelemetry()
//     .ConfigureResource(resources => resources.AddService("Ecommerce"))
//     .WithMetrics(metrices =>
//     {
//         metrices.AddAspNetCoreInstrumentation();
//         metrices.AddHttpClientInstrumentation();

//         metrices.AddOtlpExporter();
//         metrices.AddConsoleExporter();
//     })
//     .WithTracing(tracing =>
//     {
//         tracing.AddSource("MyApp.PaymentService");
//         tracing.AddAspNetCoreInstrumentation();
//         tracing.AddHttpClientInstrumentation();
//         tracing.AddEntityFrameworkCoreInstrumentation();
//         tracing.AddOtlpExporter();
//         tracing.AddConsoleExporter();
//     });

builder.Logging.AddOpenTelemetry(logging => logging.AddOtlpExporter());

builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(option =>
    {
        // option.Authority = $"{OktaSettings?.OktaDomain}/oauth2/ausjszru5jA7nhqRh5d7";
        option.Audience = "swaggeroauth";
        option.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JWT:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWT:SigningKey"])
            )
        };
    })
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.LoginPath = "/api/ecommerce/auth/login";
    });
var app = builder.Build();
app.UseEcommerceMigration();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
