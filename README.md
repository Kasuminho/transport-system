# FreightDispatch

Sistema interno de gestão para operação de freight dispatch/car hauler.

## Pré-requisitos

- .NET SDK **8.0**
- PostgreSQL (ou Neon PostgreSQL)
- Ferramenta EF Core CLI:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## 1) Restaurar dependências

```bash
dotnet restore
```

## 2) Configurar variáveis de ambiente (API)

No terminal (Linux/macOS):

```bash
export ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true"
export Jwt__Issuer="FreightDispatch"
export Jwt__Audience="FreightDispatchUsers"
export Jwt__Key="troque-por-uma-chave-forte-com-32+-chars"
```

No PowerShell (Windows):

```powershell
$env:ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true"
$env:Jwt__Issuer="FreightDispatch"
$env:Jwt__Audience="FreightDispatchUsers"
$env:Jwt__Key="troque-por-uma-chave-forte-com-32+-chars"
```

## 3) Criar migration inicial

> Execute a partir da raiz do repositório.

```bash
dotnet ef migrations add InitialCreate -p src/FreightDispatch.Infrastructure -s src/FreightDispatch.API
```

## 4) Aplicar migration

```bash
dotnet ef database update -p src/FreightDispatch.Infrastructure -s src/FreightDispatch.API
```

## 5) Rodar API

```bash
dotnet run --project src/FreightDispatch.API
```

A API sobe com:
- Controllers
- JWT Bearer
- Hangfire Server
- OpenAPI endpoint (`/openapi/v1.json`)

## 6) Rodar Blazor Server

Em outro terminal:

```bash
dotnet run --project src/FreightDispatch.Web
```

## 7) Rodar testes

```bash
dotnet test FreightDispatch.sln
```

## Jobs recorrentes (Hangfire)

- `weekly-driver-payments`: sexta às 18:00
- `monday-settlement`: segunda às 06:00
- `broker-overdue-check`: diário às 08:00

## Observações importantes

- Toda regra financeira deve passar pelo ledger (`Transaction`) — saldo não é campo persistido.
- Dispatcher fee é persistida no `Load.Create()` e não deve ser recalculada para loads antigos.
- `DateTime.UtcNow` é o padrão para datas de domínio.


## Rodando com Docker (API + Web + Postgres local)

### Subir tudo

```bash
docker compose up --build -d
```

Serviços:
- API: `http://localhost:8080`
- Web: `http://localhost:8081`
- Postgres: `localhost:5432`

### Aplicar migration dentro do container da API

```bash
docker compose exec api dotnet ef database update -p src/FreightDispatch.Infrastructure -s src/FreightDispatch.API
```

> Se preferir, rode a migration localmente antes de subir os containers.

### Logs

```bash
docker compose logs -f api
docker compose logs -f web
```

### Derrubar ambiente

```bash
docker compose down
```

Para remover volume do banco também:

```bash
docker compose down -v
```
