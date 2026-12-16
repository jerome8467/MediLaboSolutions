using Factory.Engine.Service;
using Factory.Engine.Service.Interface;
using Factory.Logger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Factory.Engine.Dto.Error;
using Microsoft.AspNetCore.Mvc;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Invalid model sent to Factory
        options.InvalidModelStateResponseFactory = context =>
        {
            IErrorService errorService = context.HttpContext.RequestServices.GetRequiredService<IErrorService>();
            ILogger<Program> logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();

            List<ErrorDto> errors = errorService.ConvertModelState(context.ModelState, logger);

            return new BadRequestObjectResult(errors);
        };
    });

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddHttpContextAccessor();

builder.Services.AddTransient<IOutgoingCallLogger, OutgoingCallLogger>();
builder.Services.AddTransient<IErrorService, ErrorService>();

builder.Services.AddHttpClient<IPatientService, PatientService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Microservices:Patients"]!);
});

builder.Services.AddHttpClient<IHistoricService, HistoricService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Microservices:Historic"]!);
});

builder.Services.AddHttpClient<IDiabetesAlgorithmService, DiabetesAlgorithmService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Microservices:DiabetesAlgorithm"]!);
});

builder.Services.AddTransient<IPatientDetailsOrchestratorService, PatientDetailsOrchestratorService>();
builder.Services.AddTransient<IHistoricOrchestratorService, HistoricOrchestratorService>();

WebApplication app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseMiddleware<IncomingRequestMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
