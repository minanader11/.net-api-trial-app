using System.Text;
using ApiApp;
using ApiApp.Authentication;
using ApiApp.Authorization;
using ApiApp.Data;
using ApiApp.Filters;
using ApiApp.Middlewares;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ExecutionTimeAttribute>();
builder.Services.AddControllers(options=> { options.Filters.Add<ExecutionTimeFilter>();
    options.Filters.Add<PermissionBasedAuthorizationFilter>();
});

// Add Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        "Server=(localdb)\\MSSQLLocalDB;Database=Products;Trusted_Connection=True;Trust Server Certificate=True;",
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));
var jwtOPtions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>();
builder.Services.AddSingleton(jwtOPtions);
builder.Services.AddAuthentication().
    AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options => {
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOPtions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOPtions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOPtions.Key))
        };
    });
    //AddScheme<AuthenticationSchemeOptions,BasicAuthenticationHandler>("Basic",null);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Enable Swagger & Swagger UI
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<RequestTimingMiddleWare>();
app.UseHttpsRedirection();

app.UseAuthorization();


app.MapControllers();

app.Run();
