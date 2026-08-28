namespace BalzorFileManagement.Shared.Models;

/// <summary>
/// 新規フォルダー作成のリクエスト情報を表すデータ転送オブジェクト (DTO) です。
/// </summary>
public class CreateFolderRequest
{
    /// <summary>
    /// 親フォルダーの相対パスを取得または設定します。ルートフォルダー直下に作成する場合は空文字です。
    /// </summary>
    public string ParentPath { get; set; } = string.Empty;

    /// <summary>
    /// 作成する新しいフォルダーの名前を取得または設定します。
    /// </summary>
    public string FolderName { get; set; } = string.Empty;
}

