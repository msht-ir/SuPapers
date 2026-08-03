using OfficeOpenXml;
using SuPapers.Components;
using SuPapers.Models;
using SuPapers.Models.Services;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder (args);
// Set EPPlus license context (required)
ExcelPackage.License.SetNonCommercialPersonal ("Majid Sharifitehrani");

// Add services to the container.
builder.Services.AddRazorComponents ().AddInteractiveServerComponents ();
builder.Services.AddScoped<AppState> ();
builder.Services.AddMudServices ();
//add backend services
// Configure HttpClient with base address from configuration or environment
builder.Services.AddHttpClient<Services> (client =>
    {
        //var baseAddress = builder.Configuration["BaseAddress"] ?? "http://localhost:5232";  //local server: for Linux (http ONLY)
        var baseAddress = builder.Configuration ["BaseAddress"] ?? "https://localhost:7139";  //local server: for Windows
        client.BaseAddress = new Uri (baseAddress);
        client.Timeout = TimeSpan.FromSeconds (120);
    });
builder.Services.AddServerSideBlazor ();
builder.Services.AddControllers ();
var app = builder.Build ();
if (!app.Environment.IsDevelopment ())
    {
    app.UseExceptionHandler ("/Error", createScopeForErrors: true);
    app.UseHsts ();
    }
// app.UseHttpsRedirection();
app.UseStaticFiles ();
app.UseAntiforgery ();
app.MapRazorComponents<App> ().AddInteractiveServerRenderMode ();
app.MapControllers ();
app.Run ();
