using FluentValidation;
using KafalaHub.API.middleware;
using KafalaHub.Core.Payments;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Security;
using KafalaHub.Core.Service;
using KafalaHub.Core.Validators;
using KafalaHub.infra.Data;
using KafalaHub.infra.Payments;
using KafalaHub.infra.Repository;
using KafalaHub.infra.Security;
using KafalaHub.infra.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Text.Json.Serialization;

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
builder.Services.AddHttpClient<IPaymentGateway, PayPalPaymentGateway>(client =>
{

  client.BaseAddress = new Uri($"{builder.Configuration["PayPal:BaseUrl"]}");
});

// Registering AppDbContext
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services were registerd for FR-01
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestDtoValidator>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
//----------------
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

var app = builder.Build(); // ---------------------------------------------------------------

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

app.UseAuthorization();

app.MapControllers();

app.Run();
