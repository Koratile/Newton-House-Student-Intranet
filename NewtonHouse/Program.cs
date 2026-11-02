using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Profiles;
using NewtonHouse.Core.Security;
using NewtonHouse.Core.Services;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authentication.Cookies; // Add this

var builder = WebApplication.CreateBuilder(args);

// ---------- DbContext (Identity / login only — do NOT inject into MVC controllers) ----------
builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));

// ---------- AZURE Data Protection ---------- 
var blobConnectionString = builder.Configuration["DataProtectionBlob"];
var blobContainerName = "dataprotection";
var blobName = "keys.xml";

builder.Services.AddDataProtection()
    .SetApplicationName("NewtonHouse")
    .PersistKeysToAzureBlobStorage(blobConnectionString, blobContainerName, blobName);

// ---------- API client ----------
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<CookieForwardHandler>();

builder.Services.AddHttpClient<ApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
})
.AddHttpMessageHandler<CookieForwardHandler>();

builder.Services.AddHttpClient("GeminiClient");

// ---------- Security ----------
builder.Services.AddAppSecurity(builder.Environment);

// FIXED: Tell the authentication middleware where your Login page actually lives
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.AccessDeniedPath = "/Login/AccessDenied";
});

// ---------- MVC ----------
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ---------- AutoMapper ----------
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

var app = builder.Build();

// ---------- Pipeline ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Login/StatusCode?code=500");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStatusCodePagesWithReExecute("/Login/StatusCode", "?code={0}");
app.UseHttpsRedirection();

app.UseMiddleware<NewtonHouse.Middleware.SecurityHeadersMiddleware>();

// ---------- Proof of payments files ----------
app.UseStaticFiles();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

// Default route is correctly set to Login/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
