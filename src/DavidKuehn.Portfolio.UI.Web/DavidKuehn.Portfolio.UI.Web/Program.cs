using DavidKuehn.Portfolio.UI.Web.Components;
using DavidKuehn.Portfolio.UI.Web.Features.WorkExperience;
using DavidKuehn.Portfolio.UI.Web.Shared.PortfolioApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Portfolio Web API clients (called server-side only; the API key never reaches the browser).
builder.Services.AddPortfolioApi(builder.Configuration);
builder.Services.AddWorkExperience();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// Add output caching services
builder.Services.AddOutputCache(options =>
{
    options.AddBasePolicy(policy => policy.Expire(TimeSpan.FromMinutes(30))); // pages with data that doesn't change much
    //options.AddPolicy("Api60s", policy => policy.Expire(TimeSpan.FromSeconds(60)));
});

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseOutputCache();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(DavidKuehn.Portfolio.UI.Web.Client._Imports).Assembly);

app.Run();
