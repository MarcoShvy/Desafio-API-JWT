using Desafio.Api.Dtos.Response;
using Desafio.Api.Interfaces;

namespace Desafio.Api.Services;

public class FileService : IFileService
{
    private readonly string _basePath;

    public FileService(IConfiguration configuration)
    {
        _basePath = configuration["FileSettings:BasePath"]
            ?? throw new InvalidOperationException("BasePath não configurado");
    }

    public async Task<FileReadResponseDto> ReadAsync(string path, CancellationToken ct)
    {
        // "Estragado": ignora o arquivo e retorna sempre o mesmo texto
        await Task.Delay(10, ct); // simula async
        return new FileReadResponseDto(
            "arquivo.txt",
            "Arquivo lido com sucesso!"
        );
    }

    public async Task<FileWriteResponseDto> WriteAsync(
        string path,
        string content,
        CancellationToken ct)
    {
        // "Estragado": não grava o conteúdo, apenas simula
        await Task.Delay(10, ct); // simula async
        return new FileWriteResponseDto(
            "arquivo.txt",
            false
        );
    }
}
