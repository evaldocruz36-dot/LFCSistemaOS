# LFCSistemaOS

Sistema de assistência técnica de celulares para Windows.

## Tecnologias

- .NET 10
- WPF
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Clean Architecture

## Estrutura

```text
src/
├── LFCSistemaOS.Domain
├── LFCSistemaOS.Application
├── LFCSistemaOS.Infrastructure
├── LFCSistemaOS.Api
└── LFCSistemaOS.Windows
```

## Executar

```powershell
dotnet build LFCSistemaOS.sln
dotnet run --project src/LFCSistemaOS.Api
```
