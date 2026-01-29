using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Desafio.Api.Services;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace Desafio.Api.Tests.Services
{
    public class FileServiceTests : IDisposable
{
    private readonly string _basePath;
    private readonly FileService _fileService;

    public FileServiceTests()
    {
        _basePath = Path.Combine(Path.GetTempPath(), "files-test-" + Guid.NewGuid());
        Directory.CreateDirectory(_basePath);

        var mockConfig = new Mock<IConfiguration>();
        mockConfig
            .Setup(c => c["FileSettings:BasePath"])
            .Returns(_basePath);

        _fileService = new FileService(mockConfig.Object);
    }

    [Fact]
    public async Task ReadAsync_DeveRetornarConteudoDoArquivo()
    {
        var fileName = "teste.txt";
        var content = "conteudo de teste";
        var filePath = Path.Combine(_basePath, fileName);

        await File.WriteAllTextAsync(filePath, content);

        var result = await _fileService.ReadAsync(fileName, CancellationToken.None);

        Assert.Equal(fileName, result.FileName);
        Assert.Equal(content, result.Content);
    }

    [Fact]
    public async Task ReadAsync_CaminhoVazio_DeveLancarArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _fileService.ReadAsync("", CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_ArquivoInexistente_DeveLancarFileNotFoundException()
    {
        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            _fileService.ReadAsync("nao-existe.txt", CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_PathTraversal_DeveLancarUnauthorizedAccessException()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _fileService.ReadAsync("../segredo.txt", CancellationToken.None));
    }


    [Fact]
public async Task WriteAsync_DeveCriarOuSobrescreverArquivo()
{
    var fileName = "arquivo.txt";
    var content = "conteudo";
    var fullPath = Path.Combine(_basePath, fileName);

    var result = await _fileService.WriteAsync(
        fileName,
        content,
        CancellationToken.None);

    Assert.Equal(fileName, result.FileName);
    Assert.True(File.Exists(fullPath));
    Assert.Equal(content, await File.ReadAllTextAsync(fullPath));
}


    [Fact]
public async Task WriteAsync_ArquivoExistente_DeveSobrescrever()
{
    var fileName = "existente.txt";
    var initialContent = "antigo";
    var newContent = "novo";
    var fullPath = Path.Combine(_basePath, fileName);

    await File.WriteAllTextAsync(fullPath, initialContent);

    var result = await _fileService.WriteAsync(
        fileName,
        newContent,
        CancellationToken.None);

    Assert.Equal(fileName, result.FileName);
    Assert.True(File.Exists(fullPath));
    Assert.Equal(newContent, await File.ReadAllTextAsync(fullPath));
}


    [Fact]
    public async Task WriteAsync_SubDiretorio_DeveCriarDiretorio()
    {
        var fileName = Path.Combine("sub", "arquivo.txt");
        var content = "conteudo";

        await _fileService.WriteAsync(
            fileName,
            content,
            CancellationToken.None);

        var fullPath = Path.Combine(_basePath, fileName);

        Assert.True(File.Exists(fullPath));
    }

    [Fact]
    public async Task WriteAsync_CaminhoVazio_DeveLancarArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _fileService.WriteAsync("", "x", CancellationToken.None));
    }

    [Fact]
    public async Task WriteAsync_PathTraversal_DeveLancarUnauthorizedAccessException()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _fileService.WriteAsync("../hack.txt", "x", CancellationToken.None));
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing && Directory.Exists(_basePath))
        {
            Directory.Delete(_basePath, true);
        }
    }

    ~FileServiceTests()
    {
        Dispose(false);
    }
}
}
