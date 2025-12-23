using Api;
using Application.Settings.Email;
using Application.Settings.Identity;
using Application.Settings.Jwt;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var appConfig = builder.Configuration;


builder.Services.AddOptions<JwtSettings>()
    .BindConfiguration("JwtBearer")
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddOptions<IdentityAppSettings>()
    .BindConfiguration("IdentityConfig")
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddOptions<EmailSenderSettings>()
    .BindConfiguration("SmtpConfig")
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<IIdentityAppSettings, LiveIdentityAppSettings>();
builder.Services.AddSingleton<IJwtSettings>(sp => sp.GetRequiredService<IOptions<JwtSettings>>().Value);
builder.Services.AddScoped<IEmailSenderSettings, LiveEmailSenderSettings>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddApiDependencies(appConfig);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
