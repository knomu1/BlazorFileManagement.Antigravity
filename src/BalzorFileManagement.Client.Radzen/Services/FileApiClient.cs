using BalzorFileManagement.Shared.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BalzorFileManagement.Client.Radzen.Services;

/// <summary>
/// サーバー側のファイル管理 Web API と通信を行うクライアントサービスのインターフェースです。
/// </summary>
public interface IFileApiClient
{
    /// <summary>
    /// 指定された相対パスのフォルダー内コンテンツ一覧を取得します。
    /// </summary>
    /// <param name="relativePath">ルートフォルダーからの相対パス（省略時はルート）。</param>
    /// <param name="searchPattern">検索キーワード（省略時は全件）。</param>
    /// <returns>フォルダー内コンテンツ情報 (<see cref="FolderContentDto"/>)。エラー時は null。</returns>
    Task<FolderContentDto?> GetFolderContentAsync(string? relativePath = null, string? searchPattern = null);

    /// <summary>
    /// 指定されたテキストファイルの内容を取得します。
    /// </summary>
    /// <param name="relativePath">対象ファイルの相対パス。</param>
    /// <returns>テキストファイル情報 (<see cref="TextFileContentDto"/>)。エラー時は null。</returns>
    Task<TextFileContentDto?> GetTextFileContentAsync(string relativePath);

    /// <summary>
    /// 指定された親フォルダー内に新しいフォルダーを作成します。
    /// </summary>
    /// <param name="parentPath">作成先の親フォルダー相対パス。</param>
    /// <param name="folderName">新規フォルダー名。</param>
    /// <returns>作成されたフォルダーの <see cref="FileItemDto"/>。エラー時は null。</returns>
    Task<FileItemDto?> CreateFolderAsync(string parentPath, string folderName);

    /// <summary>
    /// ファイルまたはフォルダーの名前を変更します。
    /// </summary>
    /// <param name="currentRelativePath">変更対象の現在の相対パス。</param>
    /// <param name="newName">新しい名前。</param>
    /// <returns>名前変更後の <see cref="FileItemDto"/>。エラー時は null。</returns>
    Task<FileItemDto?> RenameItemAsync(string currentRelativePath, string newName);

    /// <summary>
    /// 指定されたファイルまたはフォルダーを削除します。
    /// </summary>
    /// <param name="relativePath">削除対象の相対パス。</param>
    /// <returns>操作結果 (<see cref="FileOperationResult"/>)。</returns>
    Task<FileOperationResult> DeleteItemAsync(string relativePath);

    /// <summary>
    /// 複数のファイルまたはフォルダーを一括で削除します。
    /// </summary>
    /// <param name="relativePaths">削除対象の相対パスのリスト。</param>
    /// <returns>操作結果 (<see cref="FileOperationResult"/>)。</returns>
    Task<FileOperationResult> DeleteMultipleItemsAsync(List<string> relativePaths);

    /// <summary>
    /// 指定された複数のファイルおよびフォルダーを ZIP 圧縮してバイト配列として取得します。
    /// </summary>
    /// <param name="relativePaths">アーカイブ対象の相対パスのリスト。</param>
    /// <param name="zipFileName">ZIP ファイル名。</param>
    /// <returns>ZIP データのバイト配列。エラー時は null。</returns>
    Task<byte[]?> DownloadZipAsync(List<string> relativePaths, string zipFileName = "archive.zip");

    /// <summary>
    /// ファイルをサーバーにアップロードします。
    /// </summary>
    /// <param name="parentPath">アップロード先の親フォルダー相対パス。</param>
    /// <param name="fileName">ファイル名。</param>
    /// <param name="stream">ファイルデータストリーム。</param>
    /// <param name="contentType">MIMEタイプ。</param>
    /// <param name="overwrite">上書きするかどうか。</param>
    /// <returns>アップロードされたファイルの <see cref="FileItemDto"/>。エラー時は null。</returns>
    Task<FileItemDto?> UploadFileAsync(string parentPath, string fileName, Stream stream, string contentType, bool overwrite = false);

    /// <summary>
    /// ファイルダウンロード用の URL を取得します。
    /// </summary>
    /// <param name="relativePath">対象ファイルの相対パス。</param>
    /// <returns>ダウンロード URL 文字列。</returns>
    string GetDownloadUrl(string relativePath);

    /// <summary>
    /// ファイルプレビュー（画像・PDF等）用の URL を取得します。
    /// </summary>
    /// <param name="relativePath">対象ファイルの相対パス。</param>
    /// <returns>プレビュー表示 URL 文字列。</returns>
    string GetViewUrl(string relativePath);
}

/// <summary>
/// <see cref="IFileApiClient"/> の実装クラスです。
/// </summary>
public class FileApiClient : IFileApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<FileApiClient> _logger;

    /// <summary>
    /// <see cref="FileApiClient"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="httpClient">HTTP クライアント。</param>
    /// <param name="logger">ロガー。</param>
    public FileApiClient(HttpClient httpClient, ILogger<FileApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<FolderContentDto?> GetFolderContentAsync(string? relativePath = null, string? searchPattern = null)
    {
        try
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(relativePath))
            {
                queryParams.Add($"path={Uri.EscapeDataString(relativePath)}");
            }
            if (!string.IsNullOrWhiteSpace(searchPattern))
            {
                queryParams.Add($"search={Uri.EscapeDataString(searchPattern)}");
            }

            var query = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : string.Empty;
            return await _httpClient.GetFromJsonAsync<FolderContentDto>($"api/files{query}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "フォルダー内容の取得中にエラーが発生しました: {Path}", relativePath);
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<TextFileContentDto?> GetTextFileContentAsync(string relativePath)
    {
        try
        {
            var url = $"api/files/text?path={Uri.EscapeDataString(relativePath)}";
            return await _httpClient.GetFromJsonAsync<TextFileContentDto>(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "テキストファイルの取得中にエラーが発生しました: {Path}", relativePath);
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<FileItemDto?> CreateFolderAsync(string parentPath, string folderName)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/files/folder", new CreateFolderRequest
            {
                ParentPath = parentPath,
                FolderName = folderName
            });

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<FileItemDto>();
            }

            var error = await response.Content.ReadFromJsonAsync<FileOperationResult>();
            _logger.LogWarning("フォルダー作成に失敗しました: {Message}", error?.Message);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "フォルダー作成リクエスト中にエラーが発生しました: {FolderName}", folderName);
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<FileItemDto?> RenameItemAsync(string currentRelativePath, string newName)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/files/rename", new RenameItemRequest
            {
                CurrentRelativePath = currentRelativePath,
                NewName = newName
            });

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<FileItemDto>();
            }

            var error = await response.Content.ReadFromJsonAsync<FileOperationResult>();
            _logger.LogWarning("名前変更に失敗しました: {Message}", error?.Message);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "名前変更リクエスト中にエラーが発生しました: {Path}", currentRelativePath);
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<FileOperationResult> DeleteItemAsync(string relativePath)
    {
        try
        {
            var url = $"api/files?path={Uri.EscapeDataString(relativePath)}";
            var response = await _httpClient.DeleteAsync(url);
            var result = await response.Content.ReadFromJsonAsync<FileOperationResult>();
            return result ?? FileOperationResult.Fail("レスポンスの解析に失敗しました。");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "削除リクエスト中にエラーが発生しました: {Path}", relativePath);
            return FileOperationResult.Fail($"エラー: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<FileOperationResult> DeleteMultipleItemsAsync(List<string> relativePaths)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/files/delete-multiple", new BatchDeleteRequest
            {
                RelativePaths = relativePaths
            });
            var result = await response.Content.ReadFromJsonAsync<FileOperationResult>();
            return result ?? FileOperationResult.Fail("一括削除レスポンスの解析に失敗しました。");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "一括削除リクエスト中にエラーが発生しました。");
            return FileOperationResult.Fail($"エラー: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<byte[]?> DownloadZipAsync(List<string> relativePaths, string zipFileName = "archive.zip")
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/files/download-zip", new ZipDownloadRequest
            {
                RelativePaths = relativePaths,
                ZipFileName = zipFileName
            });

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsByteArrayAsync();
            }

            _logger.LogWarning("ZIP ダウンロードリクエストが失敗ステータスを返しました: {Code}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ZIP ダウンロードリクエスト中にエラーが発生しました。");
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<FileItemDto?> UploadFileAsync(string parentPath, string fileName, Stream stream, string contentType, bool overwrite = false)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(stream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

            content.Add(streamContent, "file", fileName);
            content.Add(new StringContent(parentPath ?? string.Empty), "parentPath");
            content.Add(new StringContent(overwrite.ToString()), "overwrite");

            var response = await _httpClient.PostAsync("api/files/upload", content);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<FileItemDto>();
            }

            var error = await response.Content.ReadFromJsonAsync<FileOperationResult>();
            _logger.LogWarning("ファイルアップロードに失敗しました: {Message}", error?.Message);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ファイルアップロードリクエスト中にエラーが発生しました: {FileName}", fileName);
            return null;
        }
    }

    /// <inheritdoc />
    public string GetDownloadUrl(string relativePath)
    {
        return $"api/files/download?path={Uri.EscapeDataString(relativePath)}";
    }

    /// <inheritdoc />
    public string GetViewUrl(string relativePath)
    {
        return $"api/files/view?path={Uri.EscapeDataString(relativePath)}";
    }
}

