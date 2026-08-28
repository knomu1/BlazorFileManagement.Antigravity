namespace BalzorFileManagement.Shared.Models;

/// <summary>
/// ファイル操作（作成、削除、名前変更、アップロードなど）の実行結果を表す共通レスポンスクラスです。
/// </summary>
public class FileOperationResult
{
    /// <summary>
    /// 操作が成功したかどうかを取得または設定します。
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 結果メッセージ（成功時の案内またはエラーメッセージ）を取得または設定します。
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 成功を表すインスタンスを生成します。
    /// </summary>
    /// <param name="message">成功メッセージ（省略可）。</param>
    /// <returns>成功を表す <see cref="FileOperationResult"/> のインスタンス。</returns>
    public static FileOperationResult Ok(string message = "操作が正常に完了しました。")
    {
        return new FileOperationResult { Success = true, Message = message };
    }

    /// <summary>
    /// 失敗を表すインスタンスを生成します。
    /// </summary>
    /// <param name="errorMessage">エラーメッセージ。</param>
    /// <returns>失敗を表す <see cref="FileOperationResult"/> のインスタンス。</returns>
    public static FileOperationResult Fail(string errorMessage)
    {
        return new FileOperationResult { Success = false, Message = errorMessage };
    }
}

