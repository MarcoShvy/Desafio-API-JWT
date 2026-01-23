using Desafio.Api.Dtos.Response;

namespace Desafio.Api.Interfaces;

public interface IFileService
{
    Task<FileReadResponseDTO> ReadAsync(string path, CancellationToken ct);
    Task<FileWriteResponseDTO> WriteAsync(string path, string content, CancellationToken ct);
}
