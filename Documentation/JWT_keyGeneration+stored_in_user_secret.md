# Local Development Configuration

Before running the API, each developer must configure their local secrets using **.NET User Secrets**.

User Secrets keeps sensitive configuration values on the developer's machine instead of storing them in the shared Git repository.

## 1. Shared Application Configuration

The `appsettings.json` file contains common, non-sensitive application settings.

The JWT configuration is shared by all developers:

```json
"Jwt": {
  "Issuer": "CompleteWebApi",
  "Audience": "CompleteWebApiUsers",
  "ExpiryMinutes": 30
}
```

These settings should remain unchanged when configuring the project locally.

**Do not store database credentials or JWT signing keys in `appsettings.json`.**

## 2. Initialize User Secrets

Open a terminal in the directory containing `CompleteWebApi.csproj`.

If User Secrets have not already been initialized, run:

```bash
dotnet user-secrets init
```

This associates a local secrets store with the project.

## 3. Configure the JWT Signing Key

Each developer must generate their own secure JWT signing key.

Open PowerShell and run:

```powershell
[Convert]::ToBase64String(
    [Security.Cryptography.RandomNumberGenerator]::GetBytes(32)
)
```

Copy the generated Base64 string.

Store it using:

```bash
dotnet user-secrets set "Jwt:Key" "YOUR_GENERATED_KEY"
```

Replace `YOUR_GENERATED_KEY` with the generated value.

**Important:**
- Generate a separate key on each developer's machine.
- The key must be Base64 encoded and decode to at least 32 bytes.
- Never commit or share the actual signing key.
- JWT tokens generated using one developer's key will not validate on another developer's machine if they use different keys. Log in again to obtain a token for the local API.

## 4. Configure the MySQL Connection String

Each developer must configure their own MySQL connection string using their local database credentials.

Run:

```bash
dotnet user-secrets set "ConnectionStrings:ColdStoreDb" "Server=localhost;Port=3306;Database=coldstoredb;User ID=YOUR_USERNAME;Password=YOUR_PASSWORD;"
```

Replace:
- `YOUR_USERNAME` with your local MySQL username.
- `YOUR_PASSWORD` with your local MySQL password.

Make sure:
- MySQL Server is installed and running.
- The `coldstoredb` database exists.
- The project's database schema and seed scripts have been executed.

## 5. Verify the Configuration

To check whether your local secrets have been stored, run:

```bash
dotnet user-secrets list
```

You should see these configuration keys:

```text
Jwt:Key
ConnectionStrings:ColdStoreDb
```

Do not share screenshots or terminal output containing the actual secret values.

## 6. Configuration Responsibility

| Configuration | Location | Developer action |
|---|---|---|
| JWT Issuer | `appsettings.json` | No change |
| JWT Audience | `appsettings.json` | No change |
| JWT ExpiryMinutes | `appsettings.json` | No change |
| JWT Signing Key | User Secrets | Generate own key |
| MySQL Username | User Secrets | Use own credentials |
| MySQL Password | User Secrets | Use own credentials |
| Database Name | Connection string | Use `coldstoredb` |

## 7. Important Security Rules

- Never commit JWT signing keys, database passwords, or other sensitive credentials.
- Do not add local secrets to `appsettings.json`.
- Do not use another developer's JWT signing key.
- Keep shared application settings consistent across the team.
- User Secrets are intended for local development, not production deployment.

After completing these steps, the developer can run the API using:

```bash
dotnet run
```
