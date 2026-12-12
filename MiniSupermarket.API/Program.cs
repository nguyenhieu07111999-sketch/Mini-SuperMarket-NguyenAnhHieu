using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==================================================
// 1. CẤU HÌNH XÁC THỰC JWT BEARER
// ==================================================
var jwtSecret = builder.Configuration["JwtSettings:Secret"]
    ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        RoleClaimType = ClaimTypes.Role
    };

    // In chi tiết lỗi xác thực ra Output/Console khi test token bị từ chối
    options.Events = new JwtBearerEvents
    {
        // 1. Kiểm tra Request có gửi Token hay không
        OnMessageReceived = context =>
        {
            var authorization =
                context.Request.Headers["Authorization"].ToString();

            Console.WriteLine(
                $"[JWT HEADER] Có Authorization: " +
                $"{!string.IsNullOrEmpty(authorization)}");

            Console.WriteLine(
                $"[JWT HEADER] Đúng tiền tố Bearer: " +
                $"{authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)}");

            return Task.CompletedTask;
        },

        // 2. Kiểm tra lỗi xác thực Token
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine(
                $"[JWT ERROR] {context.Exception.GetType().Name}");

            Console.WriteLine(
                $"[JWT MESSAGE] {context.Exception.Message}");

            return Task.CompletedTask;
        },

        // 3. Token được xác thực thành công
        OnTokenValidated = context =>
        {
            var username = context.Principal?
                .Identity?.Name;

            var role = context.Principal?
                .FindFirst(ClaimTypes.Role)?.Value;

            Console.WriteLine("[JWT SUCCESS] Token hợp lệ");
            Console.WriteLine($"[USERNAME] {username}");
            Console.WriteLine($"[ROLE] {role}");

            return Task.CompletedTask;
        },

        // 4. Request bị từ chối xác thực
        OnChallenge = context =>
        {
            Console.WriteLine("[JWT CHALLENGE] 401 Unauthorized");
            Console.WriteLine($"[ERROR] {context.Error}");
            Console.WriteLine($"[DETAIL] {context.ErrorDescription}");

            return Task.CompletedTask;
        },

        // 5. Đăng nhập thành công nhưng không đủ quyền
        OnForbidden = context =>
        {
            Console.WriteLine("[JWT FORBIDDEN] 403 Forbidden");

            return Task.CompletedTask;
        }
    };
});

// ==================================================
// 2. ĐĂNG KÝ DỊCH VỤ PHÂN QUYỀN VÀ CONTROLLER
// ==================================================
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ==================================================
// 3. CẤU HÌNH SWAGGER HỖ TRỢ JWT BEARER
// ==================================================
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MiniSupermarket.API",
        Version = "v1",
        Description = "API quản lý hệ thống siêu thị mini"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Dán chuỗi JWT Token nhận được sau khi đăng nhập (không cần gõ lặp chữ Bearer)."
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
});

// ==================================================
// 4. KHỞI TẠO VÀ CẤU HÌNH PIPELINE
// ==================================================
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Bắt buộc gọi UseAuthentication() TRƯỚC UseAuthorization()
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
