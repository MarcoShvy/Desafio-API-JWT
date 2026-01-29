using Desafio.Api.Dtos.Response;

namespace Desafio.Api.Interfaces;

public interface IFileService
{
    Task<FileReadResponseDto> ReadAsync(string path, CancellationToken ct);
    Task<FileWriteResponseDto> WriteAsync(string path, string content, CancellationToken ct);
}
