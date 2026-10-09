# Newton House – Azure Infrastructure

All Azure resources for the Newton House Student Intranet are defined as code in [Bicep](https://learn.microsoft.com/azure/azure-resource-manager/bicep/overview). One command creates the whole environment, and running it again safely updates it.

## Architecture

```mermaid
flowchart LR
    user([Parents, students, staff]) -- "HTTPS (TLS 1.2+)" --> app

    subgraph rg["Resource group: rg-newtonhouse-prod"]
        subgraph vnet["Virtual network 10.20.0.0/16"]
            subgraph appsubnet["snet-app 10.20.1.0/24"]
                vnetint["App Service VNet integration"]
            end
            subgraph pesubnet["snet-private-endpoints 10.20.2.0/24"]
                pe["Private endpoint<br/>SQL :1433"]
            end
        end

        app["App Service (Linux, B1)<br/>.NET 10, HTTPS only"] --- vnetint
        vnetint -- "private IP only" --> pe
        pe --> sql[("Azure SQL Database<br/>public access disabled")]
        dns["Private DNS zone<br/>privatelink.database.windows.net"] -.-> vnet

        app -- telemetry --> ai["Application Insights"]
        ai --> law["Log Analytics workspace"]
        sql -- diagnostics --> law
        test["Uptime test<br/>/health every 10 min, 3 regions"] --> app
        test --> alerts["Alerts: availability, 5xx,<br/>response time, health check"]
        alerts --> email([Email])
    end

    gh["GitHub Actions"] -- "OIDC, no stored passwords" --> id["Managed identity<br/>Website Contributor"]
    id --> app
```

## What gets created

| Resource | Purpose |
|---|---|
| Virtual network with 2 subnets and NSGs | App subnet (delegated to App Service) and a private-endpoint subnet that only accepts SQL traffic from the app subnet |
| App Service plan (Linux, B1) and Web App | Hosts the ASP.NET Core app on .NET 10 |
| Azure SQL server and database (Basic) | Stores the school data; public network access is disabled |
| Private endpoint and private DNS zone | Gives the database a private IP inside the VNet, so it is never reachable from the internet |
| Log Analytics workspace and Application Insights | Collects logs, requests, errors and performance data |
| Standard availability test | Calls `/health` (which includes a database check) from 3 regions every 10 minutes |
| 4 metric alerts and an action group | Emails you when the site is down, errors spike, responses are slow, or the health check fails |
| User-assigned managed identity with a GitHub federated credential | Lets GitHub Actions deploy with short-lived tokens; no deployment password is stored anywhere |

## Security controls

| Control | Where |
|---|---|
| HTTPS only, HTTP redirected | `httpsOnly: true` on the Web App |
| TLS 1.2 minimum | `minTlsVersion` on the Web App, its deployment endpoint and the SQL server |
| Database not on the internet | `publicNetworkAccess: 'Disabled'` plus a private endpoint |
| All outbound app traffic through the VNet | `vnetRouteAllEnabled: true` |
| Network segmentation | NSG on the private-endpoint subnet only allows TCP 1433 from the app subnet |
| No FTP, no basic-auth publishing | `ftpsState: 'Disabled'` and both basic publishing credential policies set to `false` |
| No secrets in the repository | Passwords are passed as `@secure()` parameters from environment variables and stored in App Service's encrypted settings |
| Passwordless CI/CD | GitHub OpenID Connect, federated to a managed identity scoped to this Web App only |
| Health monitoring | App Service health check on `/health/live` records instance health for the health-check alert; with 2+ instances, App Service also replaces unhealthy ones |
| Backups | 7-day point-in-time restore on the database |

## Deploy

Run this in **Azure Cloud Shell (Bash)**, which already has the Azure CLI, Bicep and jq installed:

```bash
git clone https://github.com/EMGPRS/insy7315-2026-task-2-staplesarlo.git
cd insy7315-2026-task-2-staplesarlo
git checkout hosting
bash infra/deploy.sh
```

The script:

1. Checks which regions your subscription allows.
2. Registers the Azure resource providers.
3. Asks for an alert email and a demo-account password.
4. Generates a strong SQL password.
5. Deploys everything, then prints the site URL and the values to add to GitHub.

To use a different region or resource group:

```bash
LOCATION=westeurope RESOURCE_GROUP=rg-newtonhouse-test bash infra/deploy.sh
```

## Remove everything

```bash
bash infra/destroy.sh
```

## Estimated cost

These are approximate monthly prices in USD at the time of writing. They vary by region, so check the [Azure pricing calculator](https://azure.microsoft.com/pricing/calculator/).

| Item | Approx. per month |
|---|---|
| App Service plan B1 (Linux) | ~$13 |
| Azure SQL Database Basic | ~$5 |
| Private endpoint | ~$7–8 |
| Availability test (about 13,000 runs) | ~$10 |
| Log Analytics / Application Insights (1 GB/day cap) | ~$0–3 |
| **Total** | **roughly $35–40** |

On the $100 Azure for Students credit, this runs for about 2–3 months. Delete the resource group once the project has been marked.
