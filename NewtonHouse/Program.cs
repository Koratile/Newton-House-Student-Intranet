using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Profiles;
using NewtonHouse.Core.Security;
using NewtonHouse.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- DbContext (Identity / login only — do NOT inject into MVC controllers) ----------
builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));

// ---------- Data Protection (shared key ring with the API) ----------
var keysDir = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
    ".newtonhouse-keys");
Directory.CreateDirectory(keysDir);

builder.Services.AddDataProtection()
    .SetApplicationName("NewtonHouse")
    .PersistKeysToFileSystem(new DirectoryInfo(keysDir));

// ---------- API client ----------
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<CookieForwardHandler>();

builder.Services.AddHttpClient<ApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
})
.AddHttpMessageHandler<CookieForwardHandler>();

// ---------- Security ----------
builder.Services.AddAppSecurity(builder.Environment);

// ---------- MVC ----------
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ---------- AutoMapper ----------
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);


// ---------- Forms ----------
builder.Services.AddScoped<FormSubmissionService>();
var app = builder.Build();

// ---------- Pipeline ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();