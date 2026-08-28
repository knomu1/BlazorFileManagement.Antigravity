namespace BalzorFileManagement.Shared.Models;

/// <summary>
/// 複数ファイル・フォルダーの ZIP 一括ダウンロードリクエストを表すデータ転送オブジェクト (DTO) です。
/// </summary>
public class ZipDownloadRequest
{
    /// <summary>
    /// ダウンロード対象に含めるファイルまたはフォルダーの相対パスリストを取得または設定します。
    /// </summary>
    public List<string> RelativePaths { get; set; } = [];

    /// <summary>
    /// 生成する ZIP ファイルの名前（拡張子含む）を取得または設定します。
    /// </summary>
    public string ZipFileName { get; set; } = "archive.zip";
}

