using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using Bridge.App;
using Bridge.App.Services;
using Bridge.App.Training;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddSingleton<IBridgeDataService>(sp =>
    new BridgeDataService(new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) }));

builder.Services.AddSingleton(sp =>
    new TreeEditService(
        sp.GetRequiredService<IBridgeDataService>(),
        sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddSingleton<ITrainingProgressStore, TrainingProgressStore>();
builder.Services.AddSingleton<ITrainingHistoryStore, TrainingHistoryStore>();
builder.Services.AddSingleton<ICustomTrainingStore, CustomTrainingStore>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

await builder.Build().RunAsync();
