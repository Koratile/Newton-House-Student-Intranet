#!/usr/bin/env bash
set -euo pipefail

RESOURCE_GROUP="${RESOURCE_GROUP:-rg-newtonhouse-prod}"
LOCATION="${LOCATION:-southafricanorth}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

bold() { printf '\n\033[1m%s\033[0m\n' "$1"; }

bold "Newton House - Azure deployment"
az account show --query "{subscription:name, user:user.name}" -o table

allowed=$(az policy assignment list --query "[?parameters.listOfAllowedLocations].parameters.listOfAllowedLocations.value | [0]" -o tsv 2>/dev/null || true)
if [[ -n "${allowed}" ]]; then
  echo "Your subscription only allows these regions: ${allowed}"
  if ! grep -qw "${LOCATION}" <<< "${allowed}"; then
    echo "'${LOCATION}' is not allowed. Re-run with LOCATION=<one of the regions above> ./deploy.sh"
    exit 1
  fi
fi

bold "Registering Azure resource providers (first run only, can take a few minutes)"
for ns in Microsoft.Web Microsoft.Sql Microsoft.Network Microsoft.Insights Microsoft.OperationalInsights Microsoft.ManagedIdentity Microsoft.AlertsManagement; do
  state=$(az provider show --namespace "$ns" --query registrationState -o tsv 2>/dev/null || echo "NotRegistered")
  if [[ "$state" != "Registered" ]]; then
    echo "  registering $ns"
    az provider register --namespace "$ns" --wait
  fi
done

if [[ -z "${NH_ALERT_EMAIL:-}" ]]; then
  read -rp "Email address for uptime and error alerts: " NH_ALERT_EMAIL
fi

if [[ -z "${NH_DEMO_PASSWORD:-}" ]]; then
  while true; do
    read -rsp "Password for the demo accounts (admin, teacher, parent, student): " NH_DEMO_PASSWORD; echo
    read -rsp "Type it again: " confirm; echo
    if [[ "$NH_DEMO_PASSWORD" != "$confirm" ]]; then
      echo "The passwords don't match. Try again."
    elif [[ ${#NH_DEMO_PASSWORD} -lt 8 || ! "$NH_DEMO_PASSWORD" =~ [A-Z] || ! "$NH_DEMO_PASSWORD" =~ [a-z] || ! "$NH_DEMO_PASSWORD" =~ [0-9] || ! "$NH_DEMO_PASSWORD" =~ [^A-Za-z0-9] ]]; then
      echo "Use at least 8 characters with upper and lower case letters, a number and a symbol."
    else
      break
    fi
  done
fi

if [[ -z "${NH_SQL_PASSWORD:-}" ]]; then
  NH_SQL_PASSWORD="Nh!$(openssl rand -base64 24 | tr -dc 'A-Za-z0-9' | head -c 24)9a"
fi

export NH_ALERT_EMAIL NH_DEMO_PASSWORD NH_SQL_PASSWORD

bold "Creating resource group ${RESOURCE_GROUP} in ${LOCATION}"
az group create --name "$RESOURCE_GROUP" --location "$LOCATION" --tags project=NewtonHouse module=INSY7315 -o none

bold "Deploying infrastructure (about 10-15 minutes)"
deployment="newtonhouse-$(date +%Y%m%d%H%M%S)"
az deployment group create \
  --resource-group "$RESOURCE_GROUP" \
  --name "$deployment" \
  --template-file "$SCRIPT_DIR/main.bicep" \
  --parameters "$SCRIPT_DIR/main.bicepparam" \
  -o none

outputs=$(az deployment group show --resource-group "$RESOURCE_GROUP" --name "$deployment" --query properties.outputs -o json)
out() { jq -r ".$1.value" <<< "$outputs"; }

bold "Done. Your site"
echo "  URL:          $(out siteUrl)"
echo "  Health check: $(out healthUrl)"
echo "  Web app:      $(out webAppName)"
echo "  SQL server:   $(out sqlServerName) (private endpoint only, no public access)"

bold "Add these to GitHub: repo Settings > Secrets and variables > Actions"
echo "  Secret    AZURE_CLIENT_ID        $(out githubClientId)"
echo "  Secret    AZURE_TENANT_ID        $(out tenantId)"
echo "  Secret    AZURE_SUBSCRIPTION_ID  $(out subscriptionId)"
echo "  Variable  AZURE_WEBAPP_NAME      $(out webAppName)"
echo
echo "Then create an environment called 'production' under Settings > Environments."
echo "The site shows an error page until the first deploy from GitHub Actions."
