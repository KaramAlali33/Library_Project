using LibraryProject.API.Common;
using LibraryProject.API.Middleware;
using LibraryProject.API.Services;
using LibraryProject.Core.Common;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;
using LibraryProject.Core.Services;
using LibraryProject.Infra.Common;
using LibraryProject.Infra.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ─── Dapper: Match Oracle SNAKE_CASE columns to PascalCase C# properties ──────
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// ─── Controllers + Model Validation → ApiResponse ────────────────────────────
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .SelectMany(e => e.Value!.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        return new BadRequestObjectResult(ApiResponse.Fail(string.Join(" | ", errors)));
    };
});

// ─── Swagger with Bearer token support ───────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Library Project API",
        Version     = "v1",
        Description = "ASP.NET Core 8 API backed by Oracle DB via Dapper stored procedures."
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Paste your JWT token here (without 'Bearer ' prefix).",
        Reference    = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", securityScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});

// ─── JWT Authentication ───────────────────────────────────────────────────────
var jwtSecret   = builder.Configuration["Jwt:Secret"]   ?? "MYTrainingJWTSecretKey2026Secure32Bytes!";
var jwtIssuer   = builder.Configuration["Jwt:Issuer"]   ?? "LibraryProjectAPI";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "LibraryProjectClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer           = true,
        ValidateAudience         = true,
        ValidateLifetime         = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer              = jwtIssuer,
        ValidAudience            = jwtAudience,
        IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
    };

    // Return ApiResponse envelope on 401 / 403
    options.Events = new JwtBearerEvents
    {
        OnChallenge = async ctx =>
        {
            ctx.HandleResponse();
            ctx.Response.StatusCode  = 401;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(
                ApiResponse.Fail("Unauthorized. Please log in and provide a valid Bearer token.")));
        },
        OnForbidden = async ctx =>
        {
            ctx.Response.StatusCode  = 403;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(
                ApiResponse.Fail("Forbidden. You do not have permission to access this resource.")));
        }
    };
});

builder.Services.AddAuthorization();

// ─── CORS — configurable via appsettings ─────────────────────────────────────
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ConfiguredOrigins", policy =>
    {
        if (allowedOrigins is { Length: > 0 })
            policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
        else
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// ─── Infrastructure ───────────────────────────────────────────────────────────
builder.Services.AddScoped<IDbContext, DbContext>();

// ─── Repositories ─────────────────────────────────────────────────────────────
builder.Services.AddScoped<IRoleRepository,          RoleRepository>();
builder.Services.AddScoped<ICategoryRepository,      CategoryRepository>();
builder.Services.AddScoped<IAuthorRepository,        AuthorRepository>();
builder.Services.AddScoped<IPublisherRepository,     PublisherRepository>();
builder.Services.AddScoped<IBorrowingRuleRepository, BorrowingRuleRepository>();
builder.Services.AddScoped<IMemberRepository,        MemberRepository>();
builder.Services.AddScoped<ILoginRepository,         LoginRepository>();
builder.Services.AddScoped<IBookRepository,          BookRepository>();
builder.Services.AddScoped<IBorrowingRepository,     BorrowingRepository>();
builder.Services.AddScoped<IDashboardRepository,     DashboardRepository>();

// ─── Domain services ──────────────────────────────────────────────────────────
builder.Services.AddScoped<IRoleService,          RoleService>();
builder.Services.AddScoped<ICategoryService,      CategoryService>();
builder.Services.AddScoped<IAuthorService,        AuthorService>();
builder.Services.AddScoped<IPublisherService,     PublisherService>();
builder.Services.AddScoped<IBorrowingRuleService, BorrowingRuleService>();
builder.Services.AddScoped<IMemberService,        MemberService>();
builder.Services.AddScoped<ILoginService,         LoginService>();
builder.Services.AddScoped<IBookService,          BookService>();
builder.Services.AddScoped<IBorrowingService,     BorrowingService>();
builder.Services.AddScoped<IDashboardService,     DashboardService>();

// ─── API-layer services ───────────────────────────────────────────────────────
builder.Services.AddSingleton<JwtTokenService>();

// ─── File upload size limit (5 MB global) ─────────────────────────────────────
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 5 * 1024 * 1024;
});

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Phase 5: Global exception handler (must be FIRST middleware) ──────────────
app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library Project API v1"));
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// ── Phase 6: Serve static files from wwwroot (book covers) ───────────────────
app.UseStaticFiles();

app.UseCors("ConfiguredOrigins");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
