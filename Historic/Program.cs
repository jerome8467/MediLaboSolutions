using Historic.Database.Context;
using Historic.Database.Repository;
using Historic.Database.Repository.Interface;
using Historic.Database.Seed;
using Historic.Engine.Service;
using Historic.Engine.Service.Interface;
using Historic.Logger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseMongoDB(
        builder.Configuration.GetConnectionString("HistoricConnection")!,
        builder.Configuration["MongoDatabaseName"]!));

builder.Services.AddTransient<INoteRepository, NoteRepository>();
builder.Services.AddTransient<INoteService, NoteService>();

builder.Services.AddAuthorization();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseMiddleware<IncomingRequestMiddleware>();
app.UseAuthorization();

app.MapControllers();
await NoteSeedData.Initialize(app.Services);
app.Run();

public partial class Program { }