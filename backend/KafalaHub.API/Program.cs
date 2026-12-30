using FluentValidation;
using Hangfire;
using Hangfire.PostgreSql;
using KafalaHub.API.Filters;
using KafalaHub.API.Middleware;
using KafalaHub.Core.Payments;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Security;
using KafalaHub.Core.Service;
using KafalaHub.Core.Service.Disbursements;
using KafalaHub.Core.Storage;
using KafalaHub.Core.Validators;
using KafalaHub.Core.Validators.Sponsorships;
using KafalaHub.infra.Data;
using KafalaHub.infra.Payments;
using KafalaHub.infra.Pdf;
using KafalaHub.infra.Repository;
using KafalaHub.infra.Security;
using KafalaHub.infra.Service;
using KafalaHub.infra.Service.AiAssistant;
using KafalaHub.infra.Settings;
using KafalaHub.infra.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using QuestPDF.Infrastructure;
using System.Text;
using System.Text.Json.Serialization;
using KafalaHub.API.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddControllers();
//
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>

{

    options.SwaggerDoc("v1", new()

    {

        Title = "KafalaHub",
        Version = "v1",

        Description = "REST API for KafalaHub, an orphan sponsorship and donations system"
    });



    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme

    {

        Type = SecuritySchemeType.Http,

        Scheme = "bearer",

        BearerFormat = "JWT",

        Description = "Paste the token from /api/Auth/login"

    });



    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement

    {

        [new OpenApiSecuritySchemeReference("Bearer", document)] = []

    });

});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("ai-chat", limiter =>
    {
        limiter.PermitLimit = 15;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });
});
// register needcategory repo + service for FR-07
builder.Services.AddScoped<INeedCategoryRepository, NeedCategoryRepository>();
builder.Services.AddScoped<INeedCategoryService, NeedCategoryService>();

// register beneficiary repo + service for FR-08
builder.Services.AddScoped<IBeneficiaryRepository, BeneficiaryRepository>();
builder.Services.AddScoped<IBeneficiaryService, BeneficiaryService>();

// Registering AppDbContext
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfire(configuration => configuration.UsePostgreSqlStorage(options =>
    {
        options.UseNpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"));
    }));

builder.Services.AddHangfireServer();
builder.Services.AddScoped<ISponsorshipRepository, SponsorshipRepository>();
builder.Services.AddScoped<ISponsorshipService, SponsorshipService>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// Services were registerd for FR-01
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestDtoValidator>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.Configure<FrontendSettings>(builder.Configuration.GetSection("Frontend"));
builder.Services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()));
//----------------
// JWT
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>(); // using the setting here in the program
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt")); // di so if any class needs it it can use it 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,

    ValidIssuer = jwt.Issuer,
    ValidAudience = jwt.Audience,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
    ClockSkew = TimeSpan.Zero
})
.AddCookie("HangfireCookie", options =>
 {
     options.Cookie.Name = "KafalaHub.Hangfire";
     options.Cookie.HttpOnly = true;
     options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
     options.Cookie.SameSite = SameSiteMode.Lax;
     options.Cookie.Path = "/hangfire";

     options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
     options.SlidingExpiration = true;
 });
builder.Services.AddAuthorization();

builder.Services.AddScoped<ITokenService, JwtTokenService>();
//----------------



// Payment 

builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IDonationRepository, DonationRepository>();
builder.Services.AddScoped<IDonationService, DonationService>();


builder.Services.AddHttpClient<IPaymentGateway, PayPalPaymentGateway>(client =>
{
    client.BaseAddress = new Uri($"{builder.Configuration["PayPal:BaseUrl"]}");
});

//-----------------------------------------    




//Dis
//---------------------------------------
builder.Services.AddScoped<IDisbursementRepository, DisbursementRepository>();
builder.Services.AddScoped<IDisbursementService, DisbursementService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateCategoryDonationDtoValidator>();

QuestPDF.Settings.License = LicenseType.Community;
builder.Services.AddScoped<IPdfService, PdfService>();
//-----------------------------------
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();
builder.Services.AddValidatorsFromAssemblyContaining<CreateSponsorshipRequestValidator>();





// AI Assistant
builder.Services.Configure<AiSettings>(builder.Configuration.GetSection("Ai"));

builder.Services.AddHttpClient<IAiAssistantService, AiAssistantService>(client =>
{
    var ai = builder.Configuration.GetSection("Ai").Get<AiSettings>();

    client.BaseAddress = new Uri(ai!.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(20);
    client.DefaultRequestHeaders.Add("x-goog-api-key", ai.ApiKey);
});



var app = builder.Build(); // ---------------------------------------------------------------
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[]
    {
        new HangfireAuthorizationFilter()
    }
});
RecurringJob.AddOrUpdate<INotificationService>(
    "payment-reminder",
    service => service.CreatePaymentReminderNotificationsAsync(),
    Cron.Daily(8),
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman")
    }
);
RecurringJob.AddOrUpdate<INotificationService>(
    "payment-due-notifications",
    service => service.CreatePaymentDueNotificationsAsync(),
    Cron.Daily(8, 5),
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman")
    }
);
RecurringJob.AddOrUpdate<ISponsorshipService>(
    "pause-overdue-sponsorships",
    service => service.PauseOverdueSponsorshipsAsync(),
    Cron.Daily(0),
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman")
    }
);
RecurringJob.AddOrUpdate<IDonationService>(
    "cleanup-pending-donations",
    service => service.CleanUpPendingDonationsAsync(),
    Cron.Daily(0, 5),
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman")
    }
);
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "KafalaHub");
    });
}



app.UseExceptionHandler();

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();

app.UseAuthorization();
app.UseStaticFiles();
app.MapControllers();

app.Run();
