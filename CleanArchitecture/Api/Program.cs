using Application; // Thêm dòng này
using Infrastructure; // Thêm dòng này
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
// using Application.IServices;
// using Application.Services;
using Application.Mappings;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// 1. Add services
// ----------------------
///
//Cấu hình JWT từ appsetting hoặc env// Controller support

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new Exception("Jwt:Key not set");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "MyApp";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "MyAppUsers";


builder.Services.AddControllers()
    .AddJsonOptions(opt =>
        opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "Demo API", Version = "v1" });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Vui lòng nhập token hợp lệ",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});
//JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // true ở production với https
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy =>
    {
        // Để được coi là "Admin", người dùng phải có role là "Admin".
        // Role này được gán khi bạn tạo JWT token cho người dùng.
        policy.RequireRole("Admin");

        // Hoặc bạn có thể yêu cầu một claim cụ thể, ví dụ:
        // policy.RequireClaim("permission", "manage_users");
    });
    options.AddPolicy("User", policy =>
    {
        policy.RequireRole("User", "Admin"); // Cả User và Admin đều được phép
    });
    // Bạn có thể thêm các policy khác ở đây
    // options.AddPolicy("Manager", policy => policy.RequireRole("Manager"));
});
builder.Services.AddControllers();

//
// CORS (cho phép frontend truy cập)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// ----------------------
// 2. Dependency Injection
// ----------------------
builder.Services.AddApplicationServices(); // Gọi phương thức mở rộng từ Application
builder.Services.AddInfrastructureServices(builder.Configuration); // Gọi phương thức mở rộng từ Infrastructure

// ----------------------
// 4. Build App
// ----------------------
var app = builder.Build();
//JWT
app.UseRouting();
app.UseAuthentication(); // quan trọng: gọi trước UseAuthorization
app.UseAuthorization();
//
// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS
app.UseCors("AllowAll");

// HTTPS Redirection
app.UseHttpsRedirection();

// Map Controllers
app.MapControllers();

app.Run();




