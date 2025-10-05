using NBP_Currency_Rates_Aggregator.APIClients;
using NBP_Currency_Rates_Aggregator.Components;
using NBP_Currency_Rates_Aggregator.DBContext;
using NBP_Currency_Rates_Aggregator.Services;
using NBP_Currency_Rates_Aggregator.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<CurrenciesDBContext>();
builder.Services.AddHttpClient<NBPAPIClient>();
builder.Services.AddScoped<NBPCurrencyTableService>();
builder.Services.AddHostedService<NBPCurrencyTableWorker>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
