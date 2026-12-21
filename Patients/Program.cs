using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Patients.Database.Context;
using Patients.Database.Repository;
using Patients.Database.Repository.Interface;
using Patients.Engine.Service;
using Patients.Engine.Service.Interface;
using Patients.Logger;
using System.Text;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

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

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PatientsConnection")));

builder.Services.AddTransient<IPatientRepository, PatientRepository>();
builder.Services.AddTransient<IPatientService, PatientService>();

WebApplication app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    // Docker : creates the database and applies the migrations, demo patients included (SQL Server only, ignored by the SQLite tests)
    DatabaseContext context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    if( context.Database.IsSqlServer())
        context.Database.Migrate();
}

app.UseAuthentication();
app.UseMiddleware<IncomingRequestMiddleware>();
app.UseAuthorization();

app.MapControllers();   
app.Run();

public partial class Program { }
