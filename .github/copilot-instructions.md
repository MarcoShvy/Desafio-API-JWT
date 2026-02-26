# Copilot Instructions for Desafio API

## Overview
This project is a .NET REST API focused on authentication and authorization using JWT, and secure reading/writing of .txt files. The API exposes protected endpoints for file operations, requiring a valid JWT token.

## Architecture
- **Controllers**: Entry points for HTTP requests. See `Controllers/AuthController.cs` and `Controllers/FileController.cs`.
- **Services**: Business logic for authentication (`Services/AuthService.cs`) and file operations (`Services/FileService.cs`).
- **DTOs**: Request/response models in `Dtos/Request/` and `Dtos/Response/`.
- **Settings**: Configuration for authentication and JWT in `Settings/AuthSettings.cs` and `Settings/JwtSettings.cs`.
- **Interfaces**: Service contracts in `Interfaces/`.
- **Test Project**: Unit tests in `Desafio.Api.Tests/Services/` using XUnit and Moq.

## Key Patterns & Conventions
- **JWT Authentication**: All protected routes require a Bearer token in the `Authorization` header. Token generation and validation logic is in `AuthService`.
- **File Operations**: File read/write endpoints expect a file path in the request body. File access is restricted to `.txt` files.
- **Configuration**: App settings are managed via `appsettings.json` and `appsettings.Development.json`.
- **Dependency Injection**: Services are injected via interfaces for testability.
- **Testing**: Use `dotnet test` to run all tests. Test credentials and settings are hardcoded in test classes (see `AuthServiceTests.cs`).

## Developer Workflows
- **Build**: `dotnet build` from the solution root.
- **Run**: `dotnet run --project Desafio.Api/Desafio.Api.csproj`.
- **Test**: `dotnet test` (see [README.md](README.md#Testes)).
- **Debug**: Use launch profiles in `Desafio.Api/Properties/launchSettings.json`.

## Integration Points
- **JWT**: Uses `System.IdentityModel.Tokens.Jwt` for token handling.
- **XUnit & Moq**: For unit testing and mocking dependencies.

## Examples
- **Login**: `POST /auth` with `{ "password": "teste01" }` returns a JWT.
- **Protected File Read**: `POST /files/read` with Bearer token and `{ "path": "filepath.txt" }`.
- **Protected File Write**: `POST /files/write` with Bearer token and `{ "path": "filepath.txt", "content": "..." }`.

## References
- [Controllers](Desafio.Api/Controllers/)
- [Services](Desafio.Api/Services/)
- [DTOs](Desafio.Api/Dtos/)
- [Settings](Desafio.Api/Settings/)
- [Tests](Desafio.Api.Tests/Services/)
- [README.md](README.md)

---
If any section is unclear or missing, please provide feedback for further refinement.