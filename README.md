# VaultRestAPISamples

C# / .NET samples for the Autodesk Vault REST API. One file per endpoint.

## Layout

```
src/VaultRestAPISamples/
├── Program.cs                  # dispatcher
└── Endpoints/
    └── CreateSession.cs        # POST /api/vault/v2/sessions
```

## Configuration

All samples read credentials from environment variables — no secrets in source.

| Variable          | Description                                  |
| ----------------- | -------------------------------------------- |
| `VAULT_BASE_URL`  | Vault host root, e.g. `http://10.50.81.120`  |
| `VAULT_USER_NAME` | Vault user name                              |
| `VAULT_PASSWORD`  | Vault password                               |
| `VAULT_SERVER`    | Vault server host                            |
| `VAULT_VAULT`     | Vault name                                   |

## Run

```powershell
$env:VAULT_BASE_URL  = "http://10.50.81.120"
$env:VAULT_USER_NAME = "..."
$env:VAULT_PASSWORD  = "..."
$env:VAULT_SERVER    = "..."
$env:VAULT_VAULT     = "..."

dotnet run --project src/VaultRestAPISamples -- sessions:create
```

## Endpoints

| Command            | Method | Path                                              |
| ------------------ | ------ | ------------------------------------------------- |
| `sessions:create`  | POST   | `/AutodeskDM/Services/api/vault/v2/sessions`      |
