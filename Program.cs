using FluentValidation;
using IMS.Data;
using IMS.Data.Models;
using IMS.Data.Repositories;
using IMS.Data.Repositories.Interfaces;
using IMS.Helpers;
using IMS.Mappings;
using IMS.Middleware;
using IMS.Services;
using IMS.Services.Interfaces;
using IMS.Validators;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers with Validation Filter
builder.Services.AddControllers(options =>
{
    options.Filters.Add<IMS.Middleware.ValidationFilter>();
});
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestDtoValidator>();

// Add AutoMapper
builder.Services.AddAutoMapper(cfg => { }, typeof(EntityToDtoProfile));

// JWT Configurations
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

// SMTP Configurations
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));

// Configure AppDbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IOtpRepository, OtpRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();

// DI Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPasswordHasher<IMS.Data.Models.User>, PasswordHasher<IMS.Data.Models.User>>();
builder.Services.AddScoped<ITenantService, TenantService>();

// Auth Configurations
var jwtSection = builder.Configuration.GetSection("Jwt");
var key = jwtSection["Key"] ?? "InventoryMS_SUPER_SECRET_KEY_CHANGE_ME_1234567890";
var issuer = jwtSection["Issuer"] ?? "InventoryMS";
var audience = jwtSection["Audience"] ?? "InventoryMS";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Swagger configs
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Inventory Management System API",
        Version = "v1",
        Description = "Single-Tenant Inventory Management System API with OTP-based Auth, RBAC, and CRUD."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter the JWT token in the format: Bearer {token}"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document),
            new List<string>()
        }
    });

    // Configure Swagger to use XML comments
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Global Exception handler
app.UseMiddleware<ExceptionHandlingMiddleware>();

Console.WriteLine("Initializing the database...");
await DbInitializer.InitializeAsync(app.Services);

// Expose Swagger UI in all environments
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

