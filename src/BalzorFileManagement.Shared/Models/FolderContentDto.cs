namespace BalzorFileManagement.Shared.Models;

/// <summary>
/// 指定フォルダー内のコンテンツ（サブフォルダー一覧およびファイル一覧）を表すデータ転送オブジェクト (DTO) です。
/// </summary>
public class FolderContentDto
{
    /// <summary>
    /// 現在のフォルダーの相対パスを取得または設定します。ルートフォルダーの場合は空文字です。
    /// </summary>
    public string CurrentPath { get; set; } = string.Empty;

    /// <summary>
    /// 親フォルダーの相対パスを取得または設定します。ルートフォルダーの場合は null です。
    /// </summary>
    public string? ParentPath { get; set; }

    /// <summary>
    /// 現在のフォルダーに含まれる項目（フォルダーおよびファイル）のリストを取得または設定します。
    /// </summary>
    public List<FileItemDto> Items { get; set; } = [];
}

