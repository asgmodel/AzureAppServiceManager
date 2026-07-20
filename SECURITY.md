# Security Guidance

## Secrets

Never commit:
- Azure client secrets
- API keys
- Publishing profiles
- Subscription credentials
- Connection strings

Use App Service environment variables, Managed Identity and Azure Key Vault.

## Azure permissions

Use least privilege. Scope the management identity to the target resource group. A broad subscription Owner role is not required and should not be used.

## Deletion protection

Deletion requires:
1. A valid `X-API-Key`
2. Exact resource name in `X-Confirm-Resource`
3. The resource not appearing in `ProtectedWebApps`
4. `DryRun=false`

## Production recommendation

API-key authentication is included for a simple self-contained project. For production, place the API behind Microsoft Entra ID and Azure API Management, and restrict ingress using private endpoints or App Service access restrictions.
