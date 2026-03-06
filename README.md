# Feature Flags Service (.NET 10)

Projeto portfólio com:
- Clean Architecture
- EF Core + SQL Server
- JWT
- FluentValidation
- Motor de regras
- Cache em memória com invalidação
- Multiambiente
- Rollout percentual
- Health Checks
- OpenTelemetry
- Serilog
- GitHub Actions
- Docker Compose

## Mermaid
```mermaid
flowchart LR
  C[Cliente] --> API[Feature Flags API]
  API --> SQL[(SQL Server)]
  API --> CACHE[(Cache)]
  API --> RULES[Motor de Regras]
```
