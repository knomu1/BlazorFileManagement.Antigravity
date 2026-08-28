using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BalzorFileManagement.Client;
using BalzorFileManagement.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Web API と通信する HttpClient の登録（ホスト元のアドレスをベースにする）
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// ファイル管理 API クライアントサービスの登録
builder.Services.AddScoped<IFileApiClient, FileApiClient>();

await builder.Build().RunAsync();
