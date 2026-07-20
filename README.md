# Azure App Service Manager API

ASP.NET Core 8 Web API for securely managing Azure App Service Web Apps through Azure Resource Manager.

## Supported operations

- List all Web Apps
- Get Web App details
- Create a Web App in an existing App Service Plan
- Update HTTPS, enabled state, App Service Plan and tags
- Start, stop and restart
- Delete with an explicit confirmation header
- Protected-resource list
- Dry-run mode
- API-key authentication
- Rate limiting
- Health check
- Swagger/OpenAPI
- Managed Identity support

## Requirements

- .NET 8 SDK
- Azure subscription
- Existing resource group
- Existing App Service Plan
- Azure CLI for local development
- A principal with permission to manage `Microsoft.Web/sites`

## 1. Configure locally

Do not commit secrets to `appsettings.json`. Use environment variables.

### PowerShell

```powershell
$env:AzureManagement__SubscriptionId="YOUR_SUBSCRIPTION_ID"
$env:AzureManagement__ResourceGroupName="YOUR_RESOURCE_GROUP"
$env:AzureManagement__DryRun="true"
$env:ApiSecurity__ApiKey="GENERATE-A-LONG-RANDOM-SECRET"
```

### Linux/macOS

```bash
export AzureManagement__SubscriptionId="YOUR_SUBSCRIPTION_ID"
export AzureManagement__ResourceGroupName="YOUR_RESOURCE_GROUP"
export AzureManagement__DryRun="true"
export ApiSecurity__ApiKey="GENERATE-A-LONG-RANDOM-SECRET"
```

## 2. Authenticate locally

```bash
az login
az account set --subscription "YOUR_SUBSCRIPTION_ID"
```

`DefaultAzureCredential` will use the Azure CLI identity locally.

## 3. Run

```bash
dotnet restore
dotnet build
dotnet run
```

Swagger:

```text
https://localhost:7180/swagger
```

Health:

```text
https://localhost:7180/health
```

## 4. Safe first test

The project starts with:

```json
"DryRun": true
```

Mutation requests will be validated and logged but Azure will not be changed.

After validating the requests and permissions:

```powershell
$env:AzureManagement__DryRun="false"
```

Restart the API.

## 5. App Service deployment

When this management API itself is hosted in Azure App Service:

1. Enable `System assigned managed identity`.
2. Assign the identity a role on the target resource group.
3. Prefer a custom RBAC role limited to required `Microsoft.Web/sites` operations.
4. Add configuration values in App Service > Environment variables.
5. Never store a client secret in source code.

Required environment variables:

```text
AzureManagement__SubscriptionId
AzureManagement__ResourceGroupName
AzureManagement__DryRun
ApiSecurity__ApiKey
```

## API endpoints

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/azure/web-apps` | List Web Apps |
| GET | `/api/azure/web-apps/{name}` | Get one Web App |
| POST | `/api/azure/web-apps` | Create |
| PATCH | `/api/azure/web-apps/{name}` | Update |
| POST | `/api/azure/web-apps/{name}/start` | Start |
| POST | `/api/azure/web-apps/{name}/stop` | Stop |
| POST | `/api/azure/web-apps/{name}/restart` | Restart |
| DELETE | `/api/azure/web-apps/{name}` | Delete |

Every management request must include:

```http
X-API-Key: YOUR_API_KEY
```

Delete also requires:

```http
X-Confirm-Resource: EXACT_WEB_APP_NAME
```

## Security notes

- Keep `DryRun=true` until permissions and payloads are verified.
- Protect the management API behind Microsoft Entra ID, API Management or a private network for production.
- Replace API-key authentication with Microsoft Entra ID for enterprise deployments.
- Scope Azure RBAC to one resource group instead of the subscription.
- Add important production names to `ProtectedWebApps`.
- Do not expose this API publicly without network restrictions and identity-based authorization.
