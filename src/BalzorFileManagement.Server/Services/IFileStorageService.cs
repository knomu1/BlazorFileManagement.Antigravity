using BalzorFileManagement.Shared.Models;

namespace BalzorFileManagement.Server.Services;

/// <summary>
/// サーバー上のファイルおよびフォルダーの管理・操作を提供するサービスのインターフェースです。
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// 指定された相対パス内のフォルダーおよびファイルの一覧を取得します。
    /// </summary>
    /// <param name="relativePath">ルートフォルダーからの相対パス（空文字または null でルート）。</param>
    /// <param name="searchPattern">検索フィルター文字列（省略時は全件）。</param>
    /// <returns>フォルダー内のコンテンツ情報 (<see cref="FolderContentDto"/>)。</returns>
    Task<FolderContentDto> GetFolderContentAsync(string? relativePath = null, string? searchPattern = null);

    /// <summary>
    /// 指定されたファイルの読み取りストリームとファイル名、MIMEタイプを取得します。
    /// </summary>
    /// <param name="relativePath">対象ファイルの相対パス。</param>
    /// <returns>ファイルストリーム、コンテンツタイプ、ファイル名のタプル。</returns>
    Task<(Stream Stream, string ContentType, string FileName)> GetFileForDownloadAsync(string relativePath);

    /// <summary>
    /// 指定されたテキストファイルの内容を文字列として読み取ります。
    /// </summary>
    /// <param name="relativePath">対象テキストファイルの相対パス。</param>
    /// <param name="maxCharacters">読み取る最大文字数（デフォルトは 100,000 文字）。</param>
    /// <returns>テキストファイルのコンテンツ情報 (<see cref="TextFileContentDto"/>)。</returns>
    Task<TextFileContentDto> ReadTextFileAsync(string relativePath, int maxCharacters = 100000);

    /// <summary>
    /// 指定された親フォルダーにファイルをアップロードして保存します。
    /// </summary>
    /// <param name="parentRelativePath">アップロード先の親フォルダー相対パス。</param>
    /// <param name="fileName">保存するファイル名。</param>
    /// <param name="contentStream">ファイルデータのストリーム。</param>
    /// <param name="overwrite">同名ファイルが存在する場合に上書きするかどうか。</param>
    /// <returns>保存されたファイルの <see cref="FileItemDto"/>。</returns>
    Task<FileItemDto> SaveFileAsync(string parentRelativePath, string fileName, Stream contentStream, bool overwrite = false);

    /// <summary>
    /// 指定された親フォルダー内に新しいフォルダーを作成します。
    /// </summary>
    /// <param name="parentRelativePath">作成先の親フォルダー相対パス。</param>
    /// <param name="folderName">作成するフォルダー名。</param>
    /// <returns>作成されたフォルダーの <see cref="FileItemDto"/>。</returns>
    Task<FileItemDto> CreateFolderAsync(string parentRelativePath, string folderName);

    /// <summary>
    /// 指定されたファイルまたはフォルダーの名前を変更します。
    /// </summary>
    /// <param name="currentRelativePath">変更対象の現在の相対パス。</param>
    /// <param name="newName">新しい名前（ファイル名またはフォルダー名）。</param>
    /// <returns>名前変更後の <see cref="FileItemDto"/>。</returns>
    Task<FileItemDto> RenameItemAsync(string currentRelativePath, string newName);

    /// <summary>
    /// 指定されたファイルまたはフォルダーを削除します。
    /// </summary>
    /// <param name="relativePath">削除対象のファイルまたはフォルダーの相対パス。</param>
    Task DeleteItemAsync(string relativePath);

    /// <summary>
    /// 複数のファイルまたはフォルダーを一括で削除します。
    /// </summary>
    /// <param name="relativePaths">削除対象の相対パスのリスト。</param>
    /// <returns>正常に削除された件数。</returns>
    Task<int> DeleteMultipleItemsAsync(IEnumerable<string> relativePaths);

    /// <summary>
    /// 指定された複数のファイルおよびフォルダーを ZIP 形式で圧縮したストリームを生成します。
    /// </summary>
    /// <param name="relativePaths">アーカイブ対象の相対パスのリスト。</param>
    /// <returns>ZIP データの読み取りストリーム。</returns>
    Task<Stream> CreateZipArchiveAsync(IEnumerable<string> relativePaths);

    /// <summary>
    /// 管理対象のルートディレクトリの絶対パスを取得します。
    /// </summary>
    /// <returns>ルートディレクトリの絶対パス。</returns>
    string GetRootDirectoryPath();
}
