using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.StaticFiles;
using System.Threading.RateLimiting;
using System.Text.Json;
using StarLink;

var builder = WebApplication.CreateBuilder(args);
var dataRoot = Path.GetFullPath(Environment.GetEnvironmentVariable("STARLINK_DATA_DIR") ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data"));
Directory.CreateDirectory(dataRoot);
builder.Services.AddSingleton(new WorkspacePaths(dataRoot));
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite($"Data Source={Path.Combine(dataRoot, "starlink.db")};Default Timeout=30"));
builder.Services.AddIdentity<Account, IdentityRole>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 10;
    o.Lockout.MaxFailedAccessAttempts = 5;
    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
}).AddEntityFrameworkStores<AppDb>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "starlink.session.v2";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
    o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAntiforgery(o => { o.HeaderName = "X-CSRF-TOKEN"; o.Cookie.Name = "starlink.csrf"; o.Cookie.SameSite = SameSiteMode.Strict; });
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 11 * 1024 * 1024);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 11 * 1024 * 1024);
builder.Services.AddAuthorization();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Access", "/register");
    options.Conventions.AddPageRoute("/Index", "/resources/{id}");
    options.Conventions.AddPageRoute("/Index", "/discussions/{id}");
    options.Conventions.AddPageRoute("/Index", "/educators/{id}");
});
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(context.Connection.RemoteIpAddress?.ToString() ?? "local", _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
var app = builder.Build();
if (Environment.GetEnvironmentVariable("RAILWAY_SERVICE_ID") is not null)
    app.UseCookiePolicy(new CookiePolicyOptions { Secure = CookieSecurePolicy.Always });
app.Use(async (context, next) =>
{
    try { await next(); }
    catch (DbUpdateConcurrencyException) { context.Response.StatusCode = 409; await context.Response.WriteAsJsonAsync(new { message = "This item changed in another session. Reload it before saving." }); }
    catch (BadHttpRequestException e) { context.Response.StatusCode = e.StatusCode; await context.Response.WriteAsJsonAsync(new { message = "The request is invalid or exceeds the upload limit." }); }
    catch (InvalidDataException) { context.Response.StatusCode = 400; await context.Response.WriteAsJsonAsync(new { message = "The supplied file or form is invalid." }); }
    catch (DbUpdateException e) when (e.InnerException is Microsoft.Data.Sqlite.SqliteException { SqliteErrorCode: 19 }) { context.Response.StatusCode = 409; await context.Response.WriteAsJsonAsync(new { message = "This change conflicts with an existing record. Reload and try again." }); }
});
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "same-origin";
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    if (context.Request.Path.StartsWithSegments("/api")) context.Response.Headers.CacheControl = "no-store";
    await next();
});
var types = new FileExtensionContentTypeProvider(); types.Mappings[".geojson"] = "application/geo+json";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = types });
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api") && !HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method))
    {
        try { await context.RequestServices.GetRequiredService<IAntiforgery>().ValidateRequestAsync(context); }
        catch (AntiforgeryValidationException) { context.Response.StatusCode = 400; await context.Response.WriteAsJsonAsync(new { message = "Your session form token expired. Refresh the page and try again." }); return; }
    }
    await next();
});
await Bootstrap.Initialize(app.Services, app.Environment.ContentRootPath, app.Configuration);
app.MapGet("/resources", () => Results.Redirect("/staffroom#resources"));
app.MapGet("/forums", () => Results.Redirect("/staffroom#forum"));
app.MapGet("/map", () => Results.Redirect("/staffroom#map"));
app.MapRazorPages();
Api.Map(app);
app.Run();
