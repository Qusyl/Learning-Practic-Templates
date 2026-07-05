using Application.Interface;
using Application.Utills;
using Domain;
using Infrastructure.Identity;
using Infrastructure.Persistance;
using Infrastructure.Persistance.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServerApi.Hubs;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddDbContext<AppDbContext>(opt => {
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
    opt.LogTo(Console.WriteLine, LogLevel.Information);
    opt.EnableSensitiveDataLogging();
});

builder.Configuration.SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IRoomRepository, RoomRepository>();

builder.Services.AddSwaggerGen(sw => {
    sw.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "ServerApi", 
        Version = "V1",
        Description = "Server Swagger"
    });
});

var jwtSection = builder.Configuration.GetSection("Jwt");

var secret = jwtSection["Key"];

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!))

    };

});
builder.Services.AddCors(settings => {
    settings.AddPolicy("MessagePolicy", policy => {
       
        policy.AllowAnyHeader();
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
 
    });
});
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
var app = builder.Build();
app.MapControllers();
app.UseForwardedHeaders();
app.UseCors("MessagePolicy");
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(s => {
        s.SwaggerEndpoint("/swagger/v1/swagger.json", "ServerApi");
        s.RoutePrefix = "swagger";

        s.EnableTryItOutByDefault();
        s.DisplayRequestDuration();
    });
   
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapHub<ChatHub>("/chat");
app.Run();


