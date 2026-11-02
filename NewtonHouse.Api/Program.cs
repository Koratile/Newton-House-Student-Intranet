using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using NewtonHouse.Api.Middleware;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Profiles;
using NewtonHouse.Core.Security;
using NewtonHouse.Core.Services;
using Azure.Storage.Blobs;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("GeminiClient");
// ---------- Database ----------
builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));

var blobConnectionString = builder.Configuration["DataProtectionBlob"]
                           ?? builder.Configuration.GetConnectionString("DataProtectionBlob");
if (!string.IsNullOrEmpty(blobConnectionString))
{
    // Use Azure Blob Storage (Production/Azure)
    builder.Services.AddDataProtection()
        .SetApplicationName("NewtonHouse")
        .PersistKeysToAzureBlobStorage(blobConnectionString, "dataprotection", "keys.xml");
}
else
{
    // Fallback for Local Development
    var keysDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".newtonhouse-keys");
    Directory.CreateDirectory(keysDir);
    builder.Services.AddDataProtection()
        .SetApplicationName("NewtonHouse")
        .PersistKeysToFileSystem(new DirectoryInfo(keysDir));
}

// ---------- Password hasher ----------//
builder.Services.AddScoped<IPasswordHasher<AppUser>, BCryptPasswordHasher>();


// ---------- Services ----------
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IConsentService, ConsentService>();
builder.Services.AddScoped<IAcademicsService, AcademicsService>();
builder.Services.AddMemoryCache();
builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, options =>
    {
        options.Cookie.Name = SecurityServiceExtensions.AuthCookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.None;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;

        options.Events.OnRedirectToLogin = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();

// ---------- Controllers + Swagger ----------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "NewtonHouse API", Version = "v1" });

    options.AddSecurityDefinition("cookieAuth", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Cookie,
        Name = SecurityServiceExtensions.AuthCookieName
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("cookieAuth", document)] = []
    });
});

// ---------- AutoMapper ----------
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

// ---------- CORS ----------
builder.Services.AddCors(options =>
{
    options.AddPolicy("MvcClient", policy =>
    {
        policy.WithOrigins(
        "https://newtonhouse-web-ewb8bwd8awcudvc6.southafricanorth-01.azurewebsites.net") //"https://localhost:7076"
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// ---------- Health checks ----------
builder.Services.AddHealthChecks()
    .AddDbContextCheck<DBContext>("database");

// ---------- PDF Generation  ----------
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

// ---------- Gemini Client ----------
builder.Services.AddHttpClient("GeminiClient");

var app = builder.Build();

//// ---------- Seed initial data ----------
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<DBContext>();
//    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
//    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

//    // db.Database.EnsureCreated();   // ← uncomment if the DB doesn't exist yet

//    await DBSeeder.SeedAsync(db, hasher, logger);
//}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
// Allows the API to serve the uploaded PDFs/Images
app.UseStaticFiles(); 
app.UseRouting();
app.UseCors("MvcClient");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();
