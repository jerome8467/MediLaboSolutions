using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Users.Database.Context;
using Users.Database.Entity;
using Users.Database.Repository;
using Users.Database.Repository.Interface;
using Users.Database.Seed;
using Users.Engine.Service;
using Users.Engine.Service.Interface;
using Users.Logger;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<UsersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("UsersConnection")));

builder.Services.AddIdentityCore<UserAccount>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<UsersDbContext>();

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

builder.Services.AddTransient<ILoginRepository, LoginRepository>();
builder.Services.AddTransient<TokenService>();
builder.Services.AddTransient<ILoginService, LoginService>();


WebApplication app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    // Docker : creates the database and applies the migrations before the seed (SQL Server only, ignored by the SQLite tests)
    UsersDbContext context = scope.ServiceProvider.GetRequiredService<UsersDbContext>();
    if (context.Database.IsSqlServer())
        context.Database.Migrate();

    RoleManager<IdentityRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await RoleSeedData.SeedRoles(roleManager);
    UserManager<UserAccount> userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserAccount>>();
    await IdentitySeedData.SeedUsers(userManager, app.Configuration);
}


// Configure the HTTP request pipeline.

app.UseAuthentication();
app.UseMiddleware<IncomingRequestMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
