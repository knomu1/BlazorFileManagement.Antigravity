using System.IO.Compression;
using System.Text;
using BalzorFileManagement.Shared.Models;
using Microsoft.AspNetCore.StaticFiles;

namespace BalzorFileManagement.Server.Services;

/// <summary>
/// サーバーのローカルファイルシステムを用いたファイルストレージサービスの実装です。
/// </summary>
public class FileStorageService : IFileStorageService
{
    private readonly string _rootDirectory;
    private readonly HashSet<string> _blockedExtensions;
    private readonly ILogger<FileStorageService> _logger;
    private readonly FileExtensionContentTypeProvider _contentTypeProvider = new();

    /// <summary>
    /// <see cref="FileStorageService"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="configuration">アプリケーション設定。</param>
    /// <param name="environment">ホスト環境情報。</param>
    /// <param name="logger">ロガー。</param>
    public FileStorageService(
        IConfiguration configuration,
        IWebHostEnvironment environment,
        ILogger<FileStorageService> logger)
    {
        _logger = logger;

        var configuredPath = configuration["FileManagement:RootDirectory"];
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            configuredPath = "ManagedStorage";
        }

        if (Path.IsPathRooted(configuredPath))
        {
            _rootDirectory = Path.GetFullPath(configuredPath);
        }
        else
        {
            _rootDirectory = Path.GetFullPath(Path.Combine(environment.ContentRootPath, configuredPath));
        }

        // 禁止拡張子のロード（未設定時はデフォルトの危険拡張子を設定）
        var blockedSection = configuration.GetSection("FileManagement:BlockedExtensions");
        var blocked = blockedSection.Exists() ? blockedSection.Get<string[]>() : null;
        blocked ??= [".exe", ".bat", ".cmd", ".sh", ".com", ".vbs", ".ps1"];
        _blockedExtensions = new HashSet<string>(blocked, StringComparer.OrdinalIgnoreCase);

        if (!Directory.Exists(_rootDirectory))
        {
            Directory.CreateDirectory(_rootDirectory);
            _logger.LogInformation("ファイル管理ルートディレクトリを作成しました: {Path}", _rootDirectory);
            CreateSampleContents();
        }
    }

    /// <inheritdoc />
    public string GetRootDirectoryPath() => _rootDirectory;

    /// <inheritdoc />
    public Task<FolderContentDto> GetFolderContentAsync(string? relativePath = null, string? searchPattern = null)
    {
        var targetPath = ResolveSecurePath(relativePath);

        if (!Directory.Exists(targetPath))
        {
            throw new DirectoryNotFoundException($"フォルダーが見つかりません: {relativePath}");
        }

        var dirInfo = new DirectoryInfo(targetPath);
        var normalizedCurrentRelative = GetRelativePathFromRoot(targetPath);

        string? parentRelative = null;
        if (!string.IsNullOrEmpty(normalizedCurrentRelative))
        {
            var parentDir = dirInfo.Parent;
            if (parentDir != null && parentDir.FullName.StartsWith(_rootDirectory, StringComparison.OrdinalIgnoreCase))
            {
                parentRelative = GetRelativePathFromRoot(parentDir.FullName);
            }
        }

        var result = new FolderContentDto
        {
            CurrentPath = normalizedCurrentRelative,
            ParentPath = parentRelative,
            Items = []
        };

        var search = string.IsNullOrWhiteSpace(searchPattern) ? "*" : $"*{searchPattern}*";

        // サブフォルダーの取得
        foreach (var subDir in dirInfo.GetDirectories(search))
        {
            if ((subDir.Attributes & FileAttributes.Hidden) != 0) continue;

            result.Items.Add(new FileItemDto
            {
                Name = subDir.Name,
                RelativePath = GetRelativePathFromRoot(subDir.FullName),
                IsDirectory = true,
                Size = null,
                Extension = string.Empty,
                LastModified = subDir.LastWriteTimeUtc
            });
        }

        // ファイルの取得
        foreach (var file in dirInfo.GetFiles(search))
        {
            if ((file.Attributes & FileAttributes.Hidden) != 0) continue;

            result.Items.Add(new FileItemDto
            {
                Name = file.Name,
                RelativePath = GetRelativePathFromRoot(file.FullName),
                IsDirectory = false,
                Size = file.Length,
                Extension = file.Extension,
                LastModified = file.LastWriteTimeUtc
            });
        }

        result.Items = result.Items
            .OrderByDescending(i => i.IsDirectory)
            .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<(Stream Stream, string ContentType, string FileName)> GetFileForDownloadAsync(string relativePath)
    {
        var targetPath = ResolveSecurePath(relativePath);

        if (!File.Exists(targetPath))
        {
            throw new FileNotFoundException($"ファイルが見つかりません: {relativePath}");
        }

        var fileInfo = new FileInfo(targetPath);
        if (!_contentTypeProvider.TryGetContentType(fileInfo.Name, out var contentType))
        {
            contentType = "application/octet-stream";
        }

        var stream = new FileStream(targetPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult((Stream: (Stream)stream, ContentType: contentType, FileName: fileInfo.Name));
    }

    /// <inheritdoc />
    public async Task<TextFileContentDto> ReadTextFileAsync(string relativePath, int maxCharacters = 100000)
    {
        var targetPath = ResolveSecurePath(relativePath);

        if (!File.Exists(targetPath))
        {
            throw new FileNotFoundException($"テキストファイルが見つかりません: {relativePath}");
        }

        var fileInfo = new FileInfo(targetPath);

        using var reader = new StreamReader(targetPath, Encoding.UTF8, true);
        var buffer = new char[maxCharacters];
        var readChars = await reader.ReadBlockAsync(buffer, 0, maxCharacters);
        var content = new string(buffer, 0, readChars);

        return new TextFileContentDto
        {
            RelativePath = GetRelativePathFromRoot(targetPath),
            FileName = fileInfo.Name,
            Content = content,
            Size = fileInfo.Length,
            LastModified = fileInfo.LastWriteTimeUtc
        };
    }

    /// <inheritdoc />
    public async Task<FileItemDto> SaveFileAsync(string parentRelativePath, string fileName, Stream contentStream, bool overwrite = false)
    {
        var parentDir = ResolveSecurePath(parentRelativePath);
        if (!Directory.Exists(parentDir))
        {
            Directory.CreateDirectory(parentDir);
        }

        var sanitizedFileName = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(sanitizedFileName))
        {
            throw new ArgumentException("有効なファイル名を指定してください。", nameof(fileName));
        }

        var extension = Path.GetExtension(sanitizedFileName);
        if (_blockedExtensions.Contains(extension))
        {
            throw new InvalidOperationException($"拡張子 '{extension}' のファイルのアップロードはセキュリティ上ブロックされています。");
        }

        var targetFilePath = Path.Combine(parentDir, sanitizedFileName);

        if (!overwrite && File.Exists(targetFilePath))
        {
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(sanitizedFileName);
            int counter = 1;

            do
            {
                targetFilePath = Path.Combine(parentDir, $"{fileNameWithoutExt} ({counter}){extension}");
                counter++;
            } while (File.Exists(targetFilePath));
        }

        using (var fileStream = new FileStream(targetFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await contentStream.CopyToAsync(fileStream);
        }

        var savedFileInfo = new FileInfo(targetFilePath);
        _logger.LogInformation("ファイルを保存しました: {Path}", targetFilePath);

        return new FileItemDto
        {
            Name = savedFileInfo.Name,
            RelativePath = GetRelativePathFromRoot(savedFileInfo.FullName),
            IsDirectory = false,
            Size = savedFileInfo.Length,
            Extension = savedFileInfo.Extension,
            LastModified = savedFileInfo.LastWriteTimeUtc
        };
    }

    /// <inheritdoc />
    public Task<FileItemDto> CreateFolderAsync(string parentRelativePath, string folderName)
    {
        var parentDir = ResolveSecurePath(parentRelativePath);
        if (!Directory.Exists(parentDir))
        {
            throw new DirectoryNotFoundException($"親フォルダーが見つかりません: {parentRelativePath}");
        }

        var invalidChars = Path.GetInvalidFileNameChars();
        if (folderName.IndexOfAny(invalidChars) >= 0 || string.IsNullOrWhiteSpace(folderName))
        {
            throw new ArgumentException("フォルダー名に無効な文字が含まれているか、空です。", nameof(folderName));
        }

        var newFolderPath = Path.Combine(parentDir, folderName.Trim());
        if (Directory.Exists(newFolderPath))
        {
            throw new InvalidOperationException($"同名のフォルダーが既に存在します: {folderName}");
        }

        Directory.CreateDirectory(newFolderPath);
        var dirInfo = new DirectoryInfo(newFolderPath);
        _logger.LogInformation("新しいフォルダーを作成しました: {Path}", newFolderPath);

        return Task.FromResult(new FileItemDto
        {
            Name = dirInfo.Name,
            RelativePath = GetRelativePathFromRoot(dirInfo.FullName),
            IsDirectory = true,
            Size = null,
            Extension = string.Empty,
            LastModified = dirInfo.LastWriteTimeUtc
        });
    }

    /// <inheritdoc />
    public Task<FileItemDto> RenameItemAsync(string currentRelativePath, string newName)
    {
        var currentFullPath = ResolveSecurePath(currentRelativePath);

        if (string.Equals(currentFullPath, _rootDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("ルートフォルダーの名前は変更できません。");
        }

        var invalidChars = Path.GetInvalidFileNameChars();
        if (newName.IndexOfAny(invalidChars) >= 0 || string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("名前に無効な文字が含まれているか、空です。", nameof(newName));
        }

        var parentDir = Path.GetDirectoryName(currentFullPath);
        if (string.IsNullOrEmpty(parentDir))
        {
            throw new InvalidOperationException("親フォルダーの取得に失敗しました。");
        }

        var destinationFullPath = Path.Combine(parentDir, newName.Trim());

        if (Directory.Exists(currentFullPath))
        {
            if (Directory.Exists(destinationFullPath) || File.Exists(destinationFullPath))
            {
                throw new InvalidOperationException($"移動先に同名項目が既に存在します: {newName}");
            }

            Directory.Move(currentFullPath, destinationFullPath);
            var dirInfo = new DirectoryInfo(destinationFullPath);
            _logger.LogInformation("フォルダー名を変更しました: {From} -> {To}", currentFullPath, destinationFullPath);

            return Task.FromResult(new FileItemDto
            {
                Name = dirInfo.Name,
                RelativePath = GetRelativePathFromRoot(dirInfo.FullName),
                IsDirectory = true,
                Size = null,
                Extension = string.Empty,
                LastModified = dirInfo.LastWriteTimeUtc
            });
        }
        else if (File.Exists(currentFullPath))
        {
            var extension = Path.GetExtension(destinationFullPath);
            if (_blockedExtensions.Contains(extension))
            {
                throw new InvalidOperationException($"拡張子 '{extension}' への変更はセキュリティ上ブロックされています。");
            }

            if (File.Exists(destinationFullPath) || Directory.Exists(destinationFullPath))
            {
                throw new InvalidOperationException($"移動先に同名項目が既に存在します: {newName}");
            }

            File.Move(currentFullPath, destinationFullPath);
            var fileInfo = new FileInfo(destinationFullPath);
            _logger.LogInformation("ファイル名を変更しました: {From} -> {To}", currentFullPath, destinationFullPath);

            return Task.FromResult(new FileItemDto
            {
                Name = fileInfo.Name,
                RelativePath = GetRelativePathFromRoot(fileInfo.FullName),
                IsDirectory = false,
                Size = fileInfo.Length,
                Extension = fileInfo.Extension,
                LastModified = fileInfo.LastWriteTimeUtc
            });
        }
        else
        {
            throw new FileNotFoundException($"変更対象のファイルまたはフォルダーが見つかりません: {currentRelativePath}");
        }
    }

    /// <inheritdoc />
    public Task DeleteItemAsync(string relativePath)
    {
        var targetFullPath = ResolveSecurePath(relativePath);

        if (string.Equals(targetFullPath, _rootDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("ルートフォルダーを削除することはできません。");
        }

        if (Directory.Exists(targetFullPath))
        {
            Directory.Delete(targetFullPath, recursive: true);
            _logger.LogInformation("フォルダーを削除しました: {Path}", targetFullPath);
        }
        else if (File.Exists(targetFullPath))
        {
            File.Delete(targetFullPath);
            _logger.LogInformation("ファイルを削除しました: {Path}", targetFullPath);
        }
        else
        {
            throw new FileNotFoundException($"削除対象が見つかりません: {relativePath}");
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<int> DeleteMultipleItemsAsync(IEnumerable<string> relativePaths)
    {
        int deletedCount = 0;
        foreach (var path in relativePaths)
        {
            try
            {
                await DeleteItemAsync(path);
                deletedCount++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "一括削除中にエラーが発生しました: {Path}", path);
            }
        }
        return deletedCount;
    }

    /// <inheritdoc />
    public async Task<Stream> CreateZipArchiveAsync(IEnumerable<string> relativePaths)
    {
        var memoryStream = new MemoryStream();

        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var relativePath in relativePaths)
            {
                var fullPath = ResolveSecurePath(relativePath);

                if (File.Exists(fullPath))
                {
                    var fileInfo = new FileInfo(fullPath);
                    var entry = archive.CreateEntry(fileInfo.Name, CompressionLevel.Optimal);
                    using var entryStream = entry.Open();
                    using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    await fileStream.CopyToAsync(entryStream);
                }
                else if (Directory.Exists(fullPath))
                {
                    var dirInfo = new DirectoryInfo(fullPath);
                    var baseDirName = dirInfo.Name;

                    foreach (var file in dirInfo.GetFiles("*", SearchOption.AllDirectories))
                    {
                        var relToFile = Path.GetRelativePath(dirInfo.FullName, file.FullName);
                        var entryName = Path.Combine(baseDirName, relToFile).Replace('\\', '/');

                        var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                        using var entryStream = entry.Open();
                        using var fileStream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read);
                        await fileStream.CopyToAsync(entryStream);
                    }
                }
            }
        }

        memoryStream.Position = 0;
        return memoryStream;
    }

    /// <summary>
    /// 相対パスを検証し、安全な絶対パスに変換します（パストラバーサル防止）。
    /// </summary>
    private string ResolveSecurePath(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return _rootDirectory;
        }

        var safeRelative = relativePath.Replace('/', Path.DirectorySeparatorChar)
                                       .Replace('\\', Path.DirectorySeparatorChar)
                                       .TrimStart(Path.DirectorySeparatorChar);

        var combinedPath = Path.GetFullPath(Path.Combine(_rootDirectory, safeRelative));

        if (!combinedPath.StartsWith(_rootDirectory, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("パストラバーサル攻撃の可能性を検知しました: {Path}", relativePath);
            throw new UnauthorizedAccessException("管理対象外のフォルダーへのアクセスは許可されていません。");
        }

        return combinedPath;
    }

    /// <summary>
    /// ルートディレクトリからの相対パス（スラッシュ区切り）を生成します。
    /// </summary>
    private string GetRelativePathFromRoot(string fullPath)
    {
        if (string.Equals(fullPath, _rootDirectory, StringComparison.OrdinalIgnoreCase))
        {
            return string.Empty;
        }

        var relative = Path.GetRelativePath(_rootDirectory, fullPath);
        return relative.Replace('\\', '/');
    }

    /// <summary>
    /// 初期表示確認用のサンプルフォルダー・ファイルを生成します。
    /// </summary>
    private void CreateSampleContents()
    {
        try
        {
            var docsDir = Path.Combine(_rootDirectory, "ドキュメント");
            var imagesDir = Path.Combine(_rootDirectory, "画像");
            Directory.CreateDirectory(docsDir);
            Directory.CreateDirectory(imagesDir);

            File.WriteAllText(
                Path.Combine(_rootDirectory, "ようこそ.txt"),
                "Blazor WASM + Web API ファイル管理アプリへようこそ！\nこのファイルはサーバー上で作成されたサンプルファイルです。");

            File.WriteAllText(
                Path.Combine(docsDir, "プロジェクト仕様書.md"),
                "# プロジェクト仕様書\n\n- フロントエンド: Blazor WebAssembly (.NET 8.0)\n- バックエンド: ASP.NET Core Web API (.NET 8.0)");

            var svgContent = """
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 600 400" width="600" height="400">
                  <defs>
                    <linearGradient id="bg" x1="0%" y1="0%" x2="100%" y2="100%">
                      <stop offset="0%" stop-color="#1e293b" />
                      <stop offset="100%" stop-color="#0f172a" />
                    </linearGradient>
                    <linearGradient id="bar1" x1="0%" y1="0%" x2="0%" y2="100%">
                      <stop offset="0%" stop-color="#38bdf8" />
                      <stop offset="100%" stop-color="#0284c7" />
                    </linearGradient>
                    <linearGradient id="bar2" x1="0%" y1="0%" x2="0%" y2="100%">
                      <stop offset="0%" stop-color="#4ade80" />
                      <stop offset="100%" stop-color="#16a34a" />
                    </linearGradient>
                  </defs>
                  <rect width="600" height="400" rx="16" fill="url(#bg)" />
                  <text x="300" y="60" fill="#f8fafc" font-size="24" font-weight="bold" font-family="sans-serif" text-anchor="middle">Blazor WASM Image Preview</text>
                  <rect x="150" y="140" width="100" height="180" rx="8" fill="url(#bar1)" />
                  <text x="200" y="125" fill="#38bdf8" font-size="16" font-family="sans-serif" font-weight="bold" text-anchor="middle">Client</text>
                  <rect x="350" y="100" width="100" height="220" rx="8" fill="url(#bar2)" />
                  <text x="400" y="85" fill="#4ade80" font-size="16" font-family="sans-serif" font-weight="bold" text-anchor="middle">Server</text>
                </svg>
                """;
            File.WriteAllText(Path.Combine(imagesDir, "サンプルグラフ.svg"), svgContent);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "初期サンプルコンテンツの作成に失敗しました。");
        }
    }
}
