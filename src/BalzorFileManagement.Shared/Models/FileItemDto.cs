namespace BalzorFileManagement.Shared.Models;

/// <summary>
/// ファイルまたはフォルダーの項目情報を表すデータ転送オブジェクト (DTO) です。
/// </summary>
public class FileItemDto
{
    /// <summary>
    /// ファイルまたはフォルダーの名前を取得または設定します。
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// ルート管理フォルダーからの相対パスを取得または設定します。
    /// </summary>
    public string RelativePath { get; set; } = string.Empty;

    /// <summary>
    /// フォルダーであるかどうかを取得または設定します。
    /// </summary>
    public bool IsDirectory { get; set; }

    /// <summary>
    /// ファイルサイズ（バイト単位）を取得または設定します。フォルダーの場合は null になります。
    /// </summary>
    public long? Size { get; set; }

    /// <summary>
    /// ファイルの拡張子（ドット付き、例: .txt）を取得または設定します。フォルダーの場合は空文字になります。
    /// </summary>
    public string Extension { get; set; } = string.Empty;

    /// <summary>
    /// 最終更新日時（UTC）を取得または設定します。
    /// </summary>
    public DateTime LastModified { get; set; }

    /// <summary>
    /// 人間が読みやすい形式のファイルサイズ文字列（例: 1.2 MB）を取得します。
    /// </summary>
    public string FormattedSize
    {
        get
        {
            if (IsDirectory || !Size.HasValue)
            {
                return "-";
            }

            double bytes = Size.Value;
            string[] units = ["B", "KB", "MB", "GB", "TB"];
            int unitIndex = 0;

            while (bytes >= 1024 && unitIndex < units.Length - 1)
            {
                bytes /= 1024;
                unitIndex++;
            }

            return $"{bytes:0.##} {units[unitIndex]}";
        }
    }

    /// <summary>
    /// 画像ファイルとしてプレビュー可能かどうかを取得します。
    /// </summary>
    public bool IsImage => !IsDirectory && Extension.ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".webp" or ".svg" => true,
        _ => false
    };

    /// <summary>
    /// テキストファイルとしてプレビュー可能かどうかを取得します。
    /// </summary>
    public bool IsText => !IsDirectory && Extension.ToLowerInvariant() switch
    {
        ".txt" or ".log" or ".md" or ".json" or ".xml" or ".csv" or ".cs" or ".js" or ".ts" or ".html" or ".css" or ".yml" or ".yaml" => true,
        _ => false
    };

    /// <summary>
    /// PDFファイルとしてプレビュー可能かどうかを取得します。
    /// </summary>
    public bool IsPdf => !IsDirectory && Extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Markdown ファイル (.md) かどうかを取得します。
    /// </summary>
    public bool IsMarkdown => !IsDirectory && Extension.Equals(".md", StringComparison.OrdinalIgnoreCase);
}
