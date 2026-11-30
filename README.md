# Atelier 9 — Sécuriser une API avec JWT

Projet **standalone** `SecureAPI_JWT` (ASP.NET Core Web API, `.NET 10`) : ASP.NET Core Identity,
émission de jetons JWT, gestion des rôles et protection d'endpoint avec `[Authorize]`.

## Lancer le projet

```powershell
cd C:\Studies\DotNet\Projects\SecureAPI_JWT
dotnet run --launch-profile https
```

- Swagger : <https://localhost:7005/swagger> (bouton **Authorize** : saisir `Bearer {token}`)
- Base de données : SQL Server LocalDB `(localdb)\MSSQLLocalDB`, base `TestApiJWT`
- La migration `InitialCreate` est appliquée automatiquement au démarrage (`DbInitializer`)
  et peut aussi être appliquée manuellement :

```powershell
dotnet ef database update
```

## Endpoints

| Méthode | URL | Description |
|---|---|---|
| POST | `/api/Auth/register` | Crée un utilisateur (rôle `User`) et renvoie un JWT |
| POST | `/api/Auth/token` | Login (email + mot de passe) et renvoie un JWT |
| POST | `/api/Auth/addrole` | Ajoute un rôle à un utilisateur |
| GET | `/WeatherForecast` | Endpoint protégé : rôle `admin` requis |

### 1. Register

```bash
curl -k -X POST https://localhost:7005/api/Auth/register \
  -H 'Content-Type: application/json' \
  -d '{"firstName":"Ali","lastName":"triki","username":"userali","email":"ali@gmail.com","password":"Ali_triki2023"}'
```

### 2. Login

```bash
curl -k -X POST https://localhost:7005/api/Auth/token \
  -H 'Content-Type: application/json' \
  -d '{"email":"ali@gmail.com","password":"Ali_triki2023"}'
```

### 3. Ajouter le rôle admin

Le rôle doit exister. `User` et `admin` sont créés au démarrage par `DbInitializer`.

Récupérer l'id de l'utilisateur :

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d TestApiJWT -E ^
  -Q "SELECT Id, Email FROM dbo.AspNetUsers WHERE Email = 'ali@gmail.com'"
```

Puis :

```bash
curl -k -X POST https://localhost:7005/api/Auth/addrole \
  -H 'Content-Type: application/json' \
  -d '{"userId":"<id-récupéré>","role":"admin"}'
```

### 4. Tester l'autorisation

```bash
# 401 : aucun token
curl -k -i https://localhost:7005/WeatherForecast

# 403 : token d'un utilisateur simple (rôle User)
curl -k -i https://localhost:7005/WeatherForecast -H 'Authorization: Bearer <user-token>'

# 200 : token admin
curl -k -i https://localhost:7005/WeatherForecast -H 'Authorization: Bearer <admin-token>'
```

Le rôle `admin` est stocké dans le claim `roles` du JWT ; `TokenValidationParameters.RoleClaimType`
est configuré sur `"roles"` (avec `JwtBearerOptions.MapInboundClaims = false`) dans `Program.cs`
pour que `[Authorize(Roles = "admin")]` fonctionne — sans cela le claim est remappé et l'API renvoie 403.

## Compte admin de démonstration

Créé automatiquement au premier lancement :

- email : `admin@secureapi.local`
- mot de passe : `Admin_12345!`

```bash
curl -k -X POST https://localhost:7005/api/Auth/token \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@secureapi.local","password":"Admin_12345!"}'
```

## Structure

```
SecureAPI_JWT/
├─ Controllers/AuthController.cs           # register / token / addrole
├─ Controllers/WeatherForecastController.cs# endpoint [Authorize(Roles = "admin")]
├─ Data/ApplicationDbContextFactory.cs     # design-time EF (migrations)
├─ Data/DbInitializer.cs                   # migrate + rôles + compte admin
├─ Helpers/JWT.cs                          # mapping de la section "JWT"
├─ Models/                                 # ApplicationUser, ApplicationDbContext, AuthModel,
│                                          # RegisterModel, TokenRequestModel, AddRoleModel
├─ Services/IAuthService.cs, AuthService.cs
├─ Migrations/InitialCreate
└─ Program.cs                              # Identity, JWT Bearer, Swagger "Authorize"
```

## Remarques sur les versions

- La durée de vie du token est définie par `JWT:DurationInDays` (30 jours par défaut).
- La clé de signature de l'atelier est conservée telle quelle dans `appsettings.json` ;
  en production, utilisez un secret (user-secrets / variables d'environnement) et une clé forte.
- Le code Swagger du chapitre utilise `Microsoft.OpenApi.Models` (OpenAPI 1.x). Avec Swashbuckle 10
  (Microsoft.OpenApi 2.x), les types sont dans `Microsoft.OpenApi` et la security requirement
  utilise `OpenApiSecuritySchemeReference` — c'est la version implémentée ici.
