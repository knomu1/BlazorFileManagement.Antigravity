using System.IO.Compression;
using System.Text;
using BalzorFileManagement.Server.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace BalzorFileManagement.Tests;

/// <summary>
/// <see cref="FileStorageService"/> のファイルシステム操作およびセキュリティ検証に関するユニットテストです。
/// </summary>
public class FileStorageServiceTests : IDisposable
{
    private readonly string _testRoot;
    private readonly FileStorageService _service;

    /// <summary>
    /// 各テスト実行前の初期化処理です。テスト用の一時ディレクトリパスを設定します。
    /// </summary>
    public FileStorageServiceTests()
    {
        _testRoot = Path.Combine(Path.GetTempPath(), "BalzorFileManagement_Tests_" + Guid.NewGuid().ToString("N"));

        var myConfiguration = new Dictionary<string, string?>
        {
            {"FileManagement:RootDirectory", _testRoot},
            {"FileManagement:BlockedExtensions:0", ".exe"},
            {"FileManagement:BlockedExtensions:1", ".bat"},
            {"FileManagement:BlockedExtensions:2", ".cmd"}
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(myConfiguration)
            .Build();

        var envMock = new Mock<IWebHostEnvironment>();
        envMock.Setup(e => e.ContentRootPath).Returns(_testRoot);

        // サービスコンストラクタ内でディレクトリ作成および初期サンプル生成が行われる
        _service = new FileStorageService(
            configuration,
            envMock.Object,
            NullLogger<FileStorageService>.Instance);
    }

    /// <summary>
    /// 各テスト終了後のクリーンアップ処理です。テスト用の一時ディレクトリを削除します。
    /// </summary>
    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_testRoot))
            {
                Directory.Delete(_testRoot, recursive: true);
            }
        }
        catch
        {
            // テストクリーンアップ時の例外は無視
        }
    }

    /// <summary>
    /// ルートフォルダー内の一覧取得が正常に行えるかをテストします。
    /// </summary>
    [Fact]
    public async Task GetFolderContentAsync_ShouldReturnInitialContents()
    {
        // Act
        var result = await _service.GetFolderContentAsync();

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Items);
        Assert.Contains(result.Items, i => i.Name == "ようこそ.txt" && !i.IsDirectory);
        Assert.Contains(result.Items, i => i.Name == "ドキュメント" && i.IsDirectory);
    }

    /// <summary>
    /// パストラバーサル（親ディレクトリ遡り攻撃）が確実に検知・遮断されるかをテストします。
    /// </summary>
    [Theory]
    [InlineData("../../")]
    [InlineData("../../../Windows/System32")]
    [InlineData(@"..\..\..\etc\passwd")]
    public async Task Security_PathTraversal_ShouldThrowUnauthorizedAccessException(string maliciousPath)
    {
        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(async () =>
        {
            await _service.GetFolderContentAsync(maliciousPath);
        });
    }

    /// <summary>
    /// ファイルの保存およびテキスト読み取りが正常に動作するかをテストします。
    /// </summary>
    [Fact]
    public async Task SaveFileAsync_And_ReadTextFileAsync_ShouldWorkCorrectly()
    {
        // Arrange
        var testContent = "ユニットテスト用データの内容です。";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(testContent));

        // Act
        var savedItem = await _service.SaveFileAsync("ドキュメント", "test_file.txt", stream);
        var readResult = await _service.ReadTextFileAsync("ドキュメント/test_file.txt");

        // Assert
        Assert.NotNull(savedItem);
        Assert.Equal("test_file.txt", savedItem.Name);
        Assert.Equal("ドキュメント/test_file.txt", savedItem.RelativePath);
        Assert.NotNull(readResult);
        Assert.Equal(testContent, readResult.Content);
    }

    /// <summary>
    /// セキュリティ上ブロックされている拡張子（.exe など）のアップロードが拒否されるかをテストします。
    /// </summary>
    [Theory]
    [InlineData("malware.exe")]
    [InlineData("script.bat")]
    [InlineData("attack.cmd")]
    public async Task SaveFileAsync_BlockedExtension_ShouldThrowInvalidOperationException(string blockedFileName)
    {
        // Arrange
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("echo hacked"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            await _service.SaveFileAsync(string.Empty, blockedFileName, stream);
        });
    }

    /// <summary>
    /// 新規フォルダーの作成が正常に動作するかをテストします。
    /// </summary>
    [Fact]
    public async Task CreateFolderAsync_ShouldCreateDirectory()
    {
        // Act
        var folder = await _service.CreateFolderAsync(string.Empty, "新規プロジェクトフォルダー");

        // Assert
        Assert.NotNull(folder);
        Assert.True(folder.IsDirectory);
        Assert.True(Directory.Exists(Path.Combine(_testRoot, "新規プロジェクトフォルダー")));
    }

    /// <summary>
    /// ファイルおよびフォルダーの名前変更が正常に動作するかをテストします。
    /// </summary>
    [Fact]
    public async Task RenameItemAsync_ShouldRenameItemSuccessfully()
    {
        // Arrange
        await _service.CreateFolderAsync(string.Empty, "リネーム前フォルダー");

        // Act
        var renamed = await _service.RenameItemAsync("リネーム前フォルダー", "リネーム後フォルダー");

        // Assert
        Assert.NotNull(renamed);
        Assert.Equal("リネーム後フォルダー", renamed.Name);
        Assert.True(Directory.Exists(Path.Combine(_testRoot, "リネーム後フォルダー")));
        Assert.False(Directory.Exists(Path.Combine(_testRoot, "リネーム前フォルダー")));
    }

    /// <summary>
    /// ファイルおよびフォルダーの削除が正常に動作するかをテストします。
    /// </summary>
    [Fact]
    public async Task DeleteItemAsync_ShouldDeleteItem()
    {
        // Arrange
        await _service.CreateFolderAsync(string.Empty, "削除対象フォルダー");

        // Act
        await _service.DeleteItemAsync("削除対象フォルダー");

        // Assert
        Assert.False(Directory.Exists(Path.Combine(_testRoot, "削除対象フォルダー")));
    }

    /// <summary>
    /// 複数項目の一括削除が正常に動作するかをテストします。
    /// </summary>
    [Fact]
    public async Task DeleteMultipleItemsAsync_ShouldDeleteAllSpecifiedItems()
    {
        // Arrange
        await _service.CreateFolderAsync(string.Empty, "一括削除1");
        await _service.CreateFolderAsync(string.Empty, "一括削除2");

        // Act
        var count = await _service.DeleteMultipleItemsAsync(["一括削除1", "一括削除2"]);

        // Assert
        Assert.Equal(2, count);
        Assert.False(Directory.Exists(Path.Combine(_testRoot, "一括削除1")));
        Assert.False(Directory.Exists(Path.Combine(_testRoot, "一括削除2")));
    }

    /// <summary>
    /// 複数ファイルおよびフォルダーを ZIP アーカイブとして圧縮生成できるかをテストします。
    /// </summary>
    [Fact]
    public async Task CreateZipArchiveAsync_ShouldCreateValidZipStream()
    {
        // Act
        using var zipStream = await _service.CreateZipArchiveAsync(["ようこそ.txt", "ドキュメント"]);

        // Assert
        Assert.NotNull(zipStream);
        Assert.True(zipStream.Length > 0);

        // ZIP として展開できるか検証
        using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read);
        Assert.NotEmpty(archive.Entries);
        Assert.Contains(archive.Entries, e => e.Name == "ようこそ.txt");
    }
}

