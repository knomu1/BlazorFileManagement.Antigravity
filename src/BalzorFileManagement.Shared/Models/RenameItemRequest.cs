namespace BalzorFileManagement.Shared.Models;

/// <summary>
/// ファイルまたはフォルダーの名前変更リクエストを表すデータ転送オブジェクト (DTO) です。
/// </summary>
public class RenameItemRequest
{
    /// <summary>
    /// 対象のファイルまたはフォルダーの現在の相対パスを取得または設定します。
    /// </summary>
    public string CurrentRelativePath { get; set; } = string.Empty;

    /// <summary>
    /// 新しい名前（ファイル名またはフォルダー名）を取得または設定します。
    /// </summary>
    public string NewName { get; set; } = string.Empty;
}

