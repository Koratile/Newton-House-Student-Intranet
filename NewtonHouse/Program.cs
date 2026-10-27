using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Profiles;
using NewtonHouse.Core.Security;
using NewtonHouse.Core.Services;
using Azure.Storage.Blobs; 


var builder = WebApplication.CreateBuilder(args);

// ---------- DbContext (Identity / login only — do NOT inject into MVC controllers) ----------
builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));

// ---------- Data Protection (shared key ring with the API) ----------
//var keysDir = Path.Combine(
//    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
//    ".newtonhouse-keys");
//Directory.CreateDirectory(keysDir);

//builder.Services.AddDataProtection()
//    .SetApplicationName("NewtonHouse")
//    .PersistKeysToFileSystem(new DirectoryInfo(keysDir));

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

// ---------- Security ----------
builder.Services.AddAppSecurity(builder.Environment);

// ---------- MVC ----------
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// ---------- AutoMapper ----------
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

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

app.UseStatusCodePagesWithReExecute("/Login/StatusCode", "?code={0}");
app.UseHttpsRedirection();

app.UseMiddleware<NewtonHouse.Middleware.SecurityHeadersMiddleware>();

// ---------- Proof of payments files ----------
app.UseStaticFiles();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();