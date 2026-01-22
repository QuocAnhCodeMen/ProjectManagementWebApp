using Blazorise;
using Blazorise.Icons.FontAwesome;
using Blazorise.Tailwind;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebServer.MainApp;
using WebServer.MainApp.Http.Handlers;
using WebServer.MainApp.Mapper;
using WebServer.MainApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

#region DI Blazorise
builder.Services
    .AddBlazorise()
    .AddTailwindProviders()
    .AddFontAwesomeIcons();

#endregion

builder.Services.AddHttpClient("ProjectManage", client =>
{
    client.BaseAddress = new Uri("http://localhost:5036");
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "HttpClientFactory-Sample");
})
.AddHttpMessageHandler<AuthTokenHandler>();
builder.Services.AddScoped<AuthTokenHandler>();

builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<ProjectMemberService>();
builder.Services.AddScoped<ResourceService>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<ChatMessageService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UserMapper>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<EventMapper>();
builder.Services.AddScoped<NotificationMapper>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<RoleService>();


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, (options) =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/forbidden";

    });
builder.Services.AddAuthorization();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();


// Cấu hình File 10MB
builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 100_000_000;
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


app.MapPost("/auth/logout", async (
    HttpContext context,
    IHttpClientFactory httpClientFactory,
    HttpClient httpClient

) =>
{
    httpClient = httpClientFactory.CreateClient("ProjectManage");
    var userIdClaim = context.User.FindFirst(ClaimTypes.Sid);
    if (userIdClaim != null)
    {
        var userId = int.Parse(userIdClaim.Value);
        await httpClient.PostAsync($"api/Auth/logout/{userId}", null);
    }

    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Redirect("/login");
});



app.Run();
