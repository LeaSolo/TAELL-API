//using ApiAngularProject.Data;
//using ApiAngularProject.Interfaces;
//using ApiAngularProject.Repositories;
//using ApiAngularProject.Services;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Options;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;
//using ProjectApi_Angular.Repositories;
//using ProjectApi_Angular.Services;
//using System.Text;

//try
//{
//    Log.Information("Starting Store API application");

//    //    var builder = WebApplication.CreateBuilder(args);

//    //    // Add Serilog
//    //    builder.Host.UseSerilog();
//    //    // Add services to the container.
//    //    // Add services to the container
//    //    builder.Services.AddControllers();
//    //    builder.Services.AddEndpointsApiExplorer();
//    //    builder.Services.AddSwaggerGen(options =>
//    //    {
//    //        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    //        {
//    //            Name = "Authorization",
//    //            Type = SecuritySchemeType.Http,
//    //            Scheme = "Bearer",
//    //            BearerFormat = "JWT",
//    //            In = ParameterLocation.Header,
//    //            Description = "Enter your JWT token in the format: Bearer {token}"
//    //        });

//    //        options.AddSecurityRequirement(new OpenApiSecurityRequirement
//    //    {
//    //        {
//    //            new OpenApiSecurityScheme
//    //            {
//    //                Reference = new OpenApiReference
//    //                {
//    //                    Type = ReferenceType.SecurityScheme,
//    //                    Id = "Bearer"
//    //                }
//    //            },
//    //            new string[] {}
//    //        }
//    //    });
//    //    });

//    //    //builder.Services.AddControllers();
//    //    builder.Services.AddControllers()
//    //    .AddJsonOptions(options =>
//    //    {
//    //        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
//    //    });
//    //// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//    //builder.Services.AddEndpointsApiExplorer();
//    //builder.Services.AddSwaggerGen();
//    ////builder.Services.AddDbContext<StoreContext>(options =>
//    ////options.UseSqlServer("Server=srv2\\pupils;DataBase=store_215739863;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=true"));

//    //// חיבור בבית למסד נתונים...
//    //builder.Services.AddDbContext<StoreContext>(options =>
//    //    options.UseSqlServer(
//    //        "Server=DESKTOP-NHDD55H;Database=Chinese_sale_215739863;Trusted_Connection=True;TrustServerCertificate=True"
//    //    ));
//    ////הזרקות

//    //builder.Services.AddScoped<IDonorRepository, DonorRepository>();
//    //builder.Services.AddScoped<IDonorService,DonorService>();
//    //builder.Services.AddScoped<IUserRepository,UserRepository>();
//    //builder.Services.AddScoped<IUserService,UserService>();
//    //builder.Services.AddScoped<ITokenService, TokenService>();
//    //builder.Services.AddScoped<IGiftRepository, GiftRepository>();
//    //builder.Services.AddScoped<IGiftService, GiftService>();
//    //builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
//    //builder.Services.AddScoped<ICategoryService, CategoryService>();
//    //builder.Services.AddScoped<ICartRepository, CartRepository>();
//    //builder.Services.AddScoped<ICartService, CartService>();
//    //builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
//    //builder.Services.AddScoped<IPurchaseService, PurchaseService>();
//    //builder.Services.AddScoped<IRaffleRepository, RaffleRepository>();
//    //builder.Services.AddScoped<IRaffleService, RaffleService>();
//    //    //builder.Services.AddScoped<IGiftRepository, GiftRepository>();
//    //    var jwtSettings = builder.Configuration.GetSection("JwtSettings");
//    //    var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured");
//    //    builder.Services.AddAuthentication(options =>
//    //    {
//    //        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    //        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//    //    })
//    //.AddJwtBearer(options =>
//    //{
//    //    options.TokenValidationParameters = new TokenValidationParameters
//    //    {
//    //        ValidateIssuer = true,
//    //        ValidateAudience = true,
//    //        ValidateLifetime = true,
//    //        ValidateIssuerSigningKey = true,
//    //        ValidIssuer = jwtSettings["Issuer"],
//    //        ValidAudience = jwtSettings["Audience"],
//    //        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
//    //        ClockSkew = TimeSpan.Zero
//    //    };

//    //    options.Events = new JwtBearerEvents
//    //    {
//    //        OnAuthenticationFailed = context =>
//    //        {
//    //            Log.Warning("JWT Authentication failed: {Error}", context.Exception.Message);
//    //            return Task.CompletedTask;
//    //        },
//    //        OnTokenValidated = context =>
//    //        {
//    //            var userId = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
//    //            Log.Debug("JWT token validated for user {UserId}", userId);
//    //            return Task.CompletedTask;
//    //        }
//    //    };
//    //});

//    //    builder.Services.AddAuthorization();

//    //    // Configure JSON options to handle circular references
//    //    builder.Services.AddControllers()
//    //        .AddJsonOptions(options =>
//    //        {
//    //            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
//    //        });

//    //    var app = builder.Build();
//    //    // Configure the HTTP request pipeline.
//    //    //if (app.Environment.IsDevelopment())
//    //    //{
//    //    //    app.UseSwagger();
//    //    //    app.UseSwaggerUI();
//    //    //}

//    //    //app.UseHttpsRedirection();

//    //    //app.UseAuthorization();

//    //    //app.MapControllers();

//    //    //app.Run();
//    //    // 1. Request Logging
//    //    app.UseRequestLogging();

//    //    //2. Rate Limiting (optional - comment out if not needed)
//    //    app.UseRateLimiting();

//    //    if (app.Environment.IsDevelopment())
//    //{
//    //app.UseSwagger();
//    //app.UseSwaggerUI();
//    //}

//    //app.UseHttpsRedirection();

//    //app.UseAuthentication();
//    //app.UseAuthorization();

//    //app.MapControllers();

//    //Log.Information("Store API is now running");
//    //app.Run();
//    //}
//    //catch (Exception ex)
//    //{
//    //    Log.Fatal(ex, "Application terminated unexpectedly");
//    //}
//    //finally
//    //{
//    //Log.CloseAndFlush();
//    //}

//    //// Make Program class accessible for testing
//    //public partial class Program { }

//    using Serilog;

//    var builder = WebApplication.CreateBuilder(args);

//    // Serilog
//    Log.Logger = new LoggerConfiguration()
//        .ReadFrom.Configuration(builder.Configuration)
//        .WriteTo.Console()
//        .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
//        .CreateLogger();

//    builder.Host.UseSerilog();

//    // Controllers
//    builder.Services.AddControllers()
//        .AddJsonOptions(options =>
//        options.JsonSerializerOptions.ReferenceHandler =
//            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

//    builder.Services.AddEndpointsApiExplorer();

//    // Swagger + JWT
//    builder.Services.AddSwaggerGen(options =>
//    {
//        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//        {
//            Name = "Authorization",
//            Type = SecuritySchemeType.Http,
//            Scheme = "Bearer",
//            BearerFormat = "JWT",
//            In = ParameterLocation.Header
//        });

//        options.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            Array.Empty<string>()
//        }
//    });
//    });

//    // DB
//    builder.Services.AddDbContext<StoreContext>(options =>
//        options.UseSqlServer(
//            "Server=DESKTOP-NHDD55H;Database=Chinese_sale_215739863;Trusted_Connection=True;TrustServerCertificate=True"
//        ));

//    // JWT
//    var jwtSettings = builder.Configuration.GetSection("JwtSettings");
//    var secretKey = jwtSettings["SecretKey"];

//    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            ValidIssuer = jwtSettings["Issuer"],
//            ValidAudience = jwtSettings["Audience"],
//            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
//            ClockSkew = TimeSpan.Zero
//        };
//    });

//    builder.Services.AddAuthorization();

//    var app = builder.Build();

//    // Logging middleware
//    app.UseSerilogRequestLogging();

//    if (app.Environment.IsDevelopment())
//    {
//        app.UseSwagger();
//        app.UseSwaggerUI();
//    }

//    app.UseHttpsRedirection();
//    app.UseAuthentication();
//    app.UseAuthorization();
//    app.MapControllers();

//    app.Run();

using ApiAngularProject.Data;
using ApiAngularProject.Interfaces;
using ApiAngularProject.Middleware;
using ApiAngularProject.Repositories;
using ApiAngularProject.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProjectApi_Angular.Repositories;
using ProjectApi_Angular.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
   
// 🔹 Controllers + JSON options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();

// 🔹 Swagger + JWT
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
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

// 🔹 Database
//builder.Services.AddDbContext<StoreContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("DefaultConnection")
//    ));
    builder.Services.AddDbContext<StoreContext>(options =>
    options.UseSqlServer(
        "Server=DESKTOP-SVITPH4;Database=Chinese_sale_329125603;Trusted_Connection=True;TrustServerCertificate=True"
    ));

// 🔹 Dependency Injection
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGiftRepository, GiftRepository>();
builder.Services.AddScoped<IDonorRepository, DonorRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<IRaffleRepository, RaffleRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IGiftService, GiftService>();
builder.Services.AddScoped<IDonorService, DonorService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IRaffleService, RaffleService>();

// 🔹 JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// 🔹 Middleware
app.UseRequestLogging();      // Middleware שכתבת בעצמך
app.UseRateLimiting();        // Middleware שכתבת בעצמך

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseAuthentication();
app.UseAuthorization();



app.MapControllers();

app.Run();

// 🔹 Partial Program class for integration tests if needed
public partial class Program { }

