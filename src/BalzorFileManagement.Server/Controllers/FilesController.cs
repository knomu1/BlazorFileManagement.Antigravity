using BalzorFileManagement.Server.Services;
using BalzorFileManagement.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace BalzorFileManagement.Server.Controllers;

/// <summary>
/// サーバー上のファイルおよびフォルダーを操作するための Web API コントローラーです。
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<FilesController> _logger;

    /// <summary>
    /// <see cref="FilesController"/> の新しいインスタンスを初期化します。
    /// </summary>
    /// <param name="fileStorageService">ファイルストレージサービス。</param>
    /// <param name="logger">ロガー。</param>
    public FilesController(IFileStorageService fileStorageService, ILogger<FilesController> logger)
    {
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    /// <summary>
    /// 指定された相対パス内のファイルおよびフォルダー一覧を取得します。
    /// </summary>
    /// <param name="path">ルートフォルダーからの相対パス（省略時はルート）。</param>
    /// <param name="search">検索キーワード（省略時は全件）。</param>
    /// <returns>フォルダー内のコンテンツ情報 (<see cref="FolderContentDto"/>)。</returns>
    [HttpGet]
    [ProducesResponseType(typeof(FolderContentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFolderContent([FromQuery] string? path = null, [FromQuery] string? search = null)
    {
        try
        {
            var content = await _fileStorageService.GetFolderContentAsync(path, search);
            return Ok(content);
        }
        catch (DirectoryNotFoundException ex)
        {
            _logger.LogWarning(ex, "フォルダーが見つかりません: {Path}", path);
            return NotFound(FileOperationResult.Fail(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "アクセス拒否: {Path}", path);
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "一覧取得中にエラーが発生しました: {Path}", path);
            return StatusCode(StatusCodes.Status500InternalServerError, FileOperationResult.Fail("サーバー内部エラーが発生しました。"));
        }
    }

    /// <summary>
    /// 指定されたファイルをダウンロードします。
    /// </summary>
    /// <param name="path">ダウンロード対象ファイルの相対パス。</param>
    /// <returns>ダウンロード用のファイルストリーム。</returns>
    [HttpGet("download")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadFile([FromQuery] string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return BadRequest(FileOperationResult.Fail("ファイルパスを指定してください。"));
        }

        try
        {
            var (stream, contentType, fileName) = await _fileStorageService.GetFileForDownloadAsync(path);
            return File(stream, contentType, fileName);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(FileOperationResult.Fail(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ダウンロード処理中にエラーが発生しました: {Path}", path);
            return StatusCode(StatusCodes.Status500InternalServerError, FileOperationResult.Fail("ダウンロードに失敗しました。"));
        }
    }

    /// <summary>
    /// 指定された複数のファイルおよびフォルダーを ZIP 圧縮して一括ダウンロードします。
    /// </summary>
    /// <param name="request">ZIP ダウンロードリクエスト情報 (<see cref="ZipDownloadRequest"/>)。</param>
    /// <returns>ZIP ファイルストリーム。</returns>
    [HttpPost("download-zip")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DownloadZip([FromBody] ZipDownloadRequest request)
    {
        if (request == null || request.RelativePaths == null || request.RelativePaths.Count == 0)
        {
            return BadRequest(FileOperationResult.Fail("ダウンロード対象のパスを1つ以上指定してください。"));
        }

        try
        {
            var zipStream = await _fileStorageService.CreateZipArchiveAsync(request.RelativePaths);
            var zipName = string.IsNullOrWhiteSpace(request.ZipFileName) ? "archive.zip" : request.ZipFileName;
            if (!zipName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                zipName += ".zip";
            }

            return File(zipStream, "application/zip", zipName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ZIP 作成処理中にエラーが発生しました。");
            return BadRequest(FileOperationResult.Fail($"ZIP作成失敗: {ex.Message}"));
        }
    }

    /// <summary>
    /// 指定されたファイルをインライン表示（画像・PDFプレビュー等）用に配信します。
    /// </summary>
    /// <param name="path">プレビュー対象ファイルの相対パス。</param>
    /// <returns>インライン表示用のファイルストリーム。</returns>
    [HttpGet("view")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ViewFile([FromQuery] string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return BadRequest(FileOperationResult.Fail("ファイルパスを指定してください。"));
        }

        try
        {
            var (stream, contentType, _) = await _fileStorageService.GetFileForDownloadAsync(path);
            return File(stream, contentType);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(FileOperationResult.Fail(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "プレビュー取得中にエラーが発生しました: {Path}", path);
            return StatusCode(StatusCodes.Status500InternalServerError, FileOperationResult.Fail("プレビューの取得に失敗しました。"));
        }
    }

    /// <summary>
    /// テキストファイルの内容を文字列として取得します。
    /// </summary>
    /// <param name="path">テキストファイルの相対パス。</param>
    /// <param name="maxCharacters">最大読み取り文字数（省略時は 100,000 文字）。</param>
    /// <returns>テキストファイルのコンテンツ情報 (<see cref="TextFileContentDto"/>)。</returns>
    [HttpGet("text")]
    [ProducesResponseType(typeof(TextFileContentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTextFileContent([FromQuery] string path, [FromQuery] int maxCharacters = 100000)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return BadRequest(FileOperationResult.Fail("ファイルパスを指定してください。"));
        }

        try
        {
            var result = await _fileStorageService.ReadTextFileAsync(path, maxCharacters);
            return Ok(result);
        }
        catch (FileNotFoundException ex)
        {
            return NotFound(FileOperationResult.Fail(ex.Message));
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "テキスト内容取得中にエラーが発生しました: {Path}", path);
            return StatusCode(StatusCodes.Status500InternalServerError, FileOperationResult.Fail("テキストの取得に失敗しました。"));
        }
    }

    /// <summary>
    /// 指定された親フォルダーに新しいファイルをアップロードします。
    /// </summary>
    /// <param name="file">アップロードするファイルデータ。</param>
    /// <param name="parentPath">保存先の親フォルダー相対パス（省略時はルート）。</param>
    /// <param name="overwrite">同名ファイルが存在する場合に上書きするかどうか。</param>
    /// <returns>保存されたファイルの項目情報 (<see cref="FileItemDto"/>)。</returns>
    [HttpPost("upload")]
    [RequestSizeLimit(100 * 1024 * 1024)]
    [ProducesResponseType(typeof(FileItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadFile(
        IFormFile? file,
        [FromForm] string? parentPath = null,
        [FromForm] bool overwrite = false)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(FileOperationResult.Fail("アップロードするファイルが選択されていません。"));
        }

        try
        {
            using var stream = file.OpenReadStream();
            var item = await _fileStorageService.SaveFileAsync(parentPath ?? string.Empty, file.FileName, stream, overwrite);
            return Ok(item);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ファイルアップロード中にエラーが発生しました: {FileName}", file.FileName);
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
    }

    /// <summary>
    /// 指定された場所に新しいフォルダーを作成します。
    /// </summary>
    /// <param name="request">フォルダー作成リクエスト情報 (<see cref="CreateFolderRequest"/>)。</param>
    /// <returns>作成されたフォルダーの項目情報 (<see cref="FileItemDto"/>)。</returns>
    [HttpPost("folder")]
    [ProducesResponseType(typeof(FileItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateFolder([FromBody] CreateFolderRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.FolderName))
        {
            return BadRequest(FileOperationResult.Fail("フォルダー名を指定してください。"));
        }

        try
        {
            var folder = await _fileStorageService.CreateFolderAsync(request.ParentPath, request.FolderName);
            return Ok(folder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "フォルダー作成中にエラーが発生しました: {Name}", request.FolderName);
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
    }

    /// <summary>
    /// ファイルまたはフォルダーの名前を変更します。
    /// </summary>
    /// <param name="request">名前変更リクエスト情報 (<see cref="RenameItemRequest"/>)。</param>
    /// <returns>名前変更後の項目情報 (<see cref="FileItemDto"/>)。</returns>
    [HttpPost("rename")]
    [ProducesResponseType(typeof(FileItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RenameItem([FromBody] RenameItemRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.CurrentRelativePath) || string.IsNullOrWhiteSpace(request.NewName))
        {
            return BadRequest(FileOperationResult.Fail("変更対象のパスと新しい名前を指定してください。"));
        }

        try
        {
            var updatedItem = await _fileStorageService.RenameItemAsync(request.CurrentRelativePath, request.NewName);
            return Ok(updatedItem);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "名前変更中にエラーが発生しました: {Path} -> {NewName}", request.CurrentRelativePath, request.NewName);
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
    }

    /// <summary>
    /// 指定されたファイルまたはフォルダーを削除します。
    /// </summary>
    /// <param name="path">削除対象のファイルまたはフォルダーの相対パス。</param>
    /// <returns>操作結果 (<see cref="FileOperationResult"/>)。</returns>
    [HttpDelete]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteItem([FromQuery] string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return BadRequest(FileOperationResult.Fail("削除対象のパスを指定してください。"));
        }

        try
        {
            await _fileStorageService.DeleteItemAsync(path);
            return Ok(FileOperationResult.Ok("削除が完了しました。"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "削除処理中にエラーが発生しました: {Path}", path);
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
    }

    /// <summary>
    /// 指定された複数のファイルまたはフォルダーを一括で削除します。
    /// </summary>
    /// <param name="request">一括削除リクエスト情報 (<see cref="BatchDeleteRequest"/>)。</param>
    /// <returns>操作結果 (<see cref="FileOperationResult"/>)。</returns>
    [HttpPost("delete-multiple")]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(FileOperationResult), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteMultipleItems([FromBody] BatchDeleteRequest request)
    {
        if (request == null || request.RelativePaths == null || request.RelativePaths.Count == 0)
        {
            return BadRequest(FileOperationResult.Fail("削除対象のパスを1つ以上指定してください。"));
        }

        try
        {
            var count = await _fileStorageService.DeleteMultipleItemsAsync(request.RelativePaths);
            return Ok(FileOperationResult.Ok($"{count} 件の項目を削除しました。"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "一括削除処理中にエラーが発生しました。");
            return BadRequest(FileOperationResult.Fail(ex.Message));
        }
    }
}
