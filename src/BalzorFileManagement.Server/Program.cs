using BalzorFileManagement.Server.Services;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------------
// サービスの登録
// -------------------------------------------------------------

// コントローラーの登録
builder.Services.AddControllers();

// CORS の登録 (React 開発サーバー等からのアクセス許可)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Swagger / OpenAPI の登録
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ファイルストレージサービスの登録
builder.Services.AddSingleton<IFileStorageService, FileStorageService>();

var app = builder.Build();

// -------------------------------------------------------------
// HTTP リクエスト パイプラインの構成
// -------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseWebAssemblyDebugging();
}

app.UseHttpsRedirection();
app.UseCors();

// フロントエンド配信モードの判定 ("React" または "Blazor")
var frontendMode = app.Configuration["Frontend:Mode"] ?? "React";
var reactDistPath = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "BalzorFileManagement.Client.React", "dist"));

if (frontendMode.Equals("React", StringComparison.OrdinalIgnoreCase) && Directory.Exists(reactDistPath))
{
    // 1. React + TypeScript (Vite ビルド成果物) の静的ファイル配信
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(reactDistPath),
        RequestPath = ""
    });

    app.UseRouting();
    app.UseAuthorization();
    app.MapControllers();

    // React SPA フォールバック
    app.MapFallbackToFile("index.html", new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(reactDistPath)
    });
}
else
{
    // 2. Blazor WebAssembly の静的ファイル配信
    app.UseBlazorFrameworkFiles();
    app.UseStaticFiles();

    app.UseRouting();
    app.UseAuthorization();
    app.MapControllers();

    // Blazor WASM フォールバック
    app.MapFallbackToFile("index.html");
}

app.Run();
