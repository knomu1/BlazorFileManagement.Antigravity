using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BalzorFileManagement.Client.Radzen;
using BalzorFileManagement.Client.Radzen.Services;
using global::Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Web API と通信する HttpClient の登録
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// ファイル管理 API クライアントサービスの登録
builder.Services.AddScoped<IFileApiClient, FileApiClient>();

// Radzen UI コンポーネントサービスの登録
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

await builder.Build().RunAsync();
