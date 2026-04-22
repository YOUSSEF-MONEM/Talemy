//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.RateLimiting;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;
//using System.Text.Json.Serialization;
//using System.Threading.RateLimiting;
//using Microsoft.Extensions.Http.Resilience;
//using Polly;
//using Talemy.API.Hubs;
//using Talemy.API.Middlewares;
//using Talemy.Application.InterfacesServices;
//using Talemy.Application.InterfacesToExternalServices;
//using Talemy.Application.Options;
//using Talemy.Application.Services;
//using Talemy.Core;
//using Talemy.Infrastructure;
//using Talemy.Infrastructure.ExternalServices;
//using Talemy.Infrastructure.MappingConfiguration;

//var builder = WebApplication.CreateBuilder(args);

//// ════════════════════════════════════════════════════
////                    Controllers
//// ════════════════════════════════════════════════════
//builder.Services.AddControllers()
//    .AddJsonOptions(options =>
//    {
//        // عشان الـ Enum يترجع String مش رقم
//        options.JsonSerializerOptions.Converters
//            .Add(new JsonStringEnumConverter());

//        // عشان مش يرجع null properties
//        options.JsonSerializerOptions.DefaultIgnoreCondition =
//            JsonIgnoreCondition.WhenWritingNull;
//    });

//builder.Services.AddEndpointsApiExplorer();

//// ════════════════════════════════════════════════════
////                    Swagger
//// ════════════════════════════════════════════════════
//builder.Services.AddSwaggerGen(options =>
//{
//    options.SwaggerDoc("v1", new() { Title = "Talemy API", Version = "v1" });

//    // عشان Swagger يبعت الـ JWT Token
//    //options.AddSecurityDefinition("Bearer", new()
//    //{
//    //    Name = "Authorization",
//    //    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
//    //    Scheme = "Bearer",
//    //    BearerFormat = "JWT",
//    //    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
//    //    Description = "أدخل الـ Token بالشكل ده: Bearer {token}"
//    //});

//    //options.AddSecurityRequirement(new()
//    //{
//    //    {
//    //        new()
//    //        {
//    //            Reference = new()
//    //            {
//    //                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
//    //                Id   = "Bearer"
//    //            }
//    //        },
//    //        Array.Empty<string>()
//    //    }
//    //});
//});

//// ════════════════════════════════════════════════════
////                    JWT
//// ════════════════════════════════════════════════════
//builder.Services.Configure<JwtOptions>(
//    builder.Configuration.GetSection("Jwt"));

//var jwtSection = builder.Configuration.GetSection("Jwt");
//var signingKey = jwtSection["SigningKey"]
//    ?? throw new InvalidOperationException("JWT SigningKey مش موجود في الـ Config");

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//    options.SaveToken = true;

//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidIssuer = jwtSection["Issuer"],
//        ValidateAudience = true,
//        ValidAudience = jwtSection["Audience"],
//        ValidateIssuerSigningKey = true,
//        IssuerSigningKey = new SymmetricSecurityKey(
//                                       Encoding.UTF8.GetBytes(signingKey)),
//        ValidateLifetime = true,
//        ClockSkew = TimeSpan.Zero
//    };

//    // ✅ مهم عشان SignalR يشتغل مع JWT
//    // SignalR بيبعت الـ Token في الـ Query String مش الـ Header
//    options.Events = new JwtBearerEvents
//    {
//        OnMessageReceived = context =>
//        {
//            var accessToken = context.Request.Query["access_token"];
//            var path = context.HttpContext.Request.Path;

//            if (!string.IsNullOrEmpty(accessToken) &&
//                path.StartsWithSegments("/hubs"))
//            {
//                context.Token = accessToken;
//            }

//            return Task.CompletedTask;
//        }
//    };
//});

//builder.Services.AddAuthorization();

//// ════════════════════════════════════════════════════
////                    Database
//// ════════════════════════════════════════════════════
//builder.Services.AddDbContext<TalemyDbContext>(options =>
//{
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("Default"),
//        sql => sql.EnableRetryOnFailure(
//            maxRetryCount: 3,
//            maxRetryDelay: TimeSpan.FromSeconds(5),
//            errorNumbersToAdd: null));
//});

//// ════════════════════════════════════════════════════
////                    Rate Limiting
//// ════════════════════════════════════════════════════
//builder.Services.AddRateLimiter(options =>
//{
//    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

//    // لـ Auth endpoints — 5 محاولات كل دقيقة
//    options.AddFixedWindowLimiter("auth", opt =>
//    {
//        opt.PermitLimit = 5;
//        opt.Window = TimeSpan.FromMinutes(1);
//        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
//        opt.QueueLimit = 0;
//    });

//    // لـ Webhook — بلا حد عشان Paymob مش بيتأخر
//    options.AddFixedWindowLimiter("webhook", opt =>
//    {
//        opt.PermitLimit = 100;
//        opt.Window = TimeSpan.FromMinutes(1);
//        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
//        opt.QueueLimit = 0;
//    });
//});

//// ════════════════════════════════════════════════════
////                    CORS
//// ════════════════════════════════════════════════════
//var allowedOrigins = builder.Configuration["AllowedOrigins"]
//    ?? throw new InvalidOperationException("AllowedOrigins مش موجود في الـ Config");

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("Frontend", policy =>
//    {
//        policy
//            .WithOrigins(allowedOrigins.Split(","))
//            .AllowAnyHeader()
//            .AllowAnyMethod()
//            .AllowCredentials(); // مهم لـ Cookie والـ SignalR
//    });
//});

//// ════════════════════════════════════════════════════
////                    SignalR
//// ════════════════════════════════════════════════════
//builder.Services.AddSignalR(options =>
//{
//    options.EnableDetailedErrors =
//        builder.Environment.IsDevelopment();
//});

//// ════════════════════════════════════════════════════
////                    Options
//// ════════════════════════════════════════════════════
//builder.Services.Configure<PaymobOptions>(
//    builder.Configuration.GetSection("Paymob"));

//// ════════════════════════════════════════════════════
////                Paymob HttpClient
//// ════════════════════════════════════════════════════
//builder.Services.AddHttpClient<IPaymobService, PaymobService>(client =>
//{
//    client.Timeout = TimeSpan.FromSeconds(30);
//})
//.AddResilienceHandler("paymob-pipeline", pipeline =>
//{
//    pipeline.AddRetry(new HttpRetryStrategyOptions
//    {
//        MaxRetryAttempts = 3,
//        Delay = TimeSpan.FromSeconds(2),
//        BackoffType = DelayBackoffType.Exponential,
//        ShouldHandle = args => args.Outcome switch
//        {
//            { Exception: HttpRequestException } => PredicateResult.True(),
//            { Result.StatusCode: >= System.Net.HttpStatusCode.InternalServerError }
//                                                => PredicateResult.True(),
//            _ => PredicateResult.False()
//        }
//    });
//});

//// ════════════════════════════════════════════════════
////             DI — Infrastructure Services
//// ════════════════════════════════════════════════════
//builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
//builder.Services.AddScoped<IFileStorageService, FileStorageService>();
//builder.Services.AddScoped<IEmailService, EmailService>();
//builder.Services.AddScoped<INotificationService, NotificationService>();

//// ════════════════════════════════════════════════════
////             DI — Application Services
//// ════════════════════════════════════════════════════
//builder.Services.AddScoped<IAuthService, AuthService>();
//builder.Services.AddScoped<IUserService, UserService>();
//builder.Services.AddScoped<ICourseService, CourseService>();
//builder.Services.AddScoped<IVideoService, VideoService>();
//builder.Services.AddScoped<IProfessionalTrackService, ProfessionalTrackService>();
//builder.Services.AddScoped<IGuardianService, GuardianService>();
//builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
//builder.Services.AddScoped<EnrollmentService>();
//builder.Services.AddScoped<IPaymentService, PaymentService>();
//builder.Services.AddScoped<IChatService, ChatService>();

//// ════════════════════════════════════════════════════
////                  Build App
//// ════════════════════════════════════════════════════
//var app = builder.Build();

//// ════════════════════════════════════════════════════
////               Auto Migration
////         بيطبق الـ Migrations تلقائياً عند الـ Start
//// ════════════════════════════════════════════════════
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<TalemyDbContext>();
//    await db.Database.MigrateAsync();
//}

//// ════════════════════════════════════════════════════
////                  Swagger
//// ════════════════════════════════════════════════════
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(options =>
//    {
//        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Talemy API v1");
//    });
//}

//// ════════════════════════════════════════════════════
////              Middleware Pipeline
////         ⚠️ الترتيب مهم جداً — لا تغيره
//// ════════════════════════════════════════════════════

//// 1 — HTTPS
//app.UseHttpsRedirection();

//// 2 — Static Files عشان الـ wwwroot تشتغل
//app.UseStaticFiles();

//// 3 — CORS قبل أي حاجة تانية
//app.UseCors("Frontend");

//// 4 — Exception Handler يمسك كل الـ Errors
//app.UseGlobalExceptionHandler();

//// 5 — Rate Limiting
//app.UseRateLimiter();

//// 6 — Authentication — قراءة الـ Token
//app.UseAuthentication();

//// 7 — Active User Check — تحقق من الحساب مفعل
//app.UseActiveUserCheck();

//// 8 — Authorization — تحقق من الصلاحيات
//app.UseAuthorization();

//// 9 — Controllers
//app.MapControllers();

//// 10 — SignalR Hub
//app.MapHub<ChatHub>("/hubs/chat");

//app.Run();



using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.IdentityModel.Tokens;
using Polly;
using System.Text;
using System.Threading.RateLimiting;
using Talemy.API.Hubs;
using Talemy.API.Middlewares;
using Talemy.Application.InterfacesServices;
using Talemy.Application.InterfacesToExternalServices;
using Talemy.Application.Options;
using Talemy.Application.Services;
using Talemy.Core;
using Talemy.Infrastructure;
using Talemy.Infrastructure.ExternalServices;
using Talemy.Infrastructure.MappingConfiguration;

var builder = WebApplication.CreateBuilder(args);

// ═══ Controllers ═══════════════════════════════════
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ═══ SignalR ════════════════════════════════════════
builder.Services.AddSignalR();


// ═══ JWT Config ════════════════════════════════════
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));

var jwtSection = builder.Configuration.GetSection("Jwt");
var signingKey = jwtSection["SigningKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSection["Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
                                       Encoding.UTF8.GetBytes(signingKey!)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// ═══ Database ══════════════════════════════════════
builder.Services.AddDbContext<TalemyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// ═══ Rate Limiting ══════════════════════════════════
builder.Services.AddRateLimiter(options =>
{
    // لـ Auth endpoints — 5 محاولات كل دقيقة
    options.AddFixedWindowLimiter("auth", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0;
    });
});

// ═══ DI — Infrastructure ═══════════════════════════
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// ═══ DI — Application Services ═════════════════════
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IVideoService, VideoService>();
builder.Services.AddScoped<IProfessionalTrackService, ProfessionalTrackService>();
builder.Services.AddScoped<IGuardianService, GuardianService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IChatService, ChatService>();

// ✅ سجلها كـ concrete class عشان الـ internal method تشتغل
builder.Services.AddScoped<EnrollmentService>();

// ✅ Singleton عشان يتشارك بين كل الـ Requests
builder.Services.AddSingleton<AdminConnectionTracker>();



// ═══ Paymob Options ════════════════════════════════
builder.Services.Configure<PaymobOptions>(
    builder.Configuration.GetSection("Paymob"));

// ═══ Paymob HttpClient ═════════════════════════════
// ═══ Paymob HttpClient ═════════════════════════════
builder.Services.AddHttpClient<IPaymobService, PaymobService>(client =>
{
    // ✅ Timeout — لو Paymob معلق منستناش للأبد
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddResilienceHandler("paymob-pipeline", pipeline =>
{
    // ✅ Retry — بيعيد المحاولة 3 مرات لو فيه مشكلة مؤقتة
    pipeline.AddRetry(new HttpRetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromSeconds(2),
        BackoffType = DelayBackoffType.Exponential,
        // بس للـ errors المؤقتة — مش لو Paymob رفض الطلب
        ShouldHandle = args => args.Outcome switch
        {
            { Exception: HttpRequestException } => PredicateResult.True(),
            { Result.StatusCode: >= System.Net.HttpStatusCode.InternalServerError }
                                                  => PredicateResult.True(),
            _ => PredicateResult.False()
        }
    });
});

// ═══ CORS (لو Frontend منفصل) ═══════════════════════
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("Frontend", policy =>
//    {
//        policy
//            .WithOrigins(builder.Configuration["AllowedOrigins"]!.Split(","))
//            .AllowAnyHeader()
//            .AllowAnyMethod()
//            .AllowCredentials(); // مهم عشان الـ Cookie بتشتغل
//    });
//});
var origins = builder.Configuration
    .GetSection("AllowedOrigins")
    .Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(origins!)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
// ═══════════════════════════════════════════════════
var app = builder.Build();
// ═══════════════════════════════════════════════════

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

// ✅ الترتيب مهم جداً
app.UseGlobalExceptionHandler();   // 1 — أول حاجة تمسك الـ Exceptions
app.UseRateLimiter();              // 2 — Rate Limiting
app.UseAuthentication();           // 3 — قراءة الـ Token
app.UseActiveUserCheck();          // 4 — تحقق من الحساب مفعل
app.UseAuthorization();            // 5 — تحقق من الصلاحيات

app.MapControllers();

app.MapHub<ChatHub>("/hubs/chat");
app.Run();