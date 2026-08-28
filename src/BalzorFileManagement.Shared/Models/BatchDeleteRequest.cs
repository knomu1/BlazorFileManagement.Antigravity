namespace BalzorFileManagement.Shared.Models;

/// <summary>
/// 複数ファイルまたはフォルダーの一括削除リクエストを表すデータ転送オブジェクト (DTO) です。
/// </summary>
public class BatchDeleteRequest
{
    /// <summary>
    /// 削除対象のファイルまたはフォルダーの相対パスリストを取得または設定します。
    /// </summary>
    public List<string> RelativePaths { get; set; } = [];
}

