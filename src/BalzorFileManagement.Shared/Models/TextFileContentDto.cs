namespace BalzorFileManagement.Shared.Models;

/// <summary>
/// テキストファイルのコンテンツとメタ情報を表すデータ転送オブジェクト (DTO) です。
/// </summary>
public class TextFileContentDto
{
    /// <summary>
    /// ファイルの相対パスを取得または設定します。
    /// </summary>
    public string RelativePath { get; set; } = string.Empty;

    /// <summary>
    /// ファイル名を取得または設定します。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// ファイルのテキスト内容を取得または設定します。
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// ファイルサイズ（バイト単位）を取得または設定します。
    /// </summary>
    public long Size { get; set; }

    /// <summary>
    /// 最終更新日時（UTC）を取得または設定します。
    /// </summary>
    public DateTime LastModified { get; set; }
}

