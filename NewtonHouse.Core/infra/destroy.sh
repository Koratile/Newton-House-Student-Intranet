#!/usr/bin/env bash
set -euo pipefail

RESOURCE_GROUP="${RESOURCE_GROUP:-rg-newtonhouse-prod}"

echo "This permanently deletes the resource group '${RESOURCE_GROUP}' and everything in it:"
az resource list --resource-group "$RESOURCE_GROUP" --query "[].{name:name, type:type}" -o table
read -rp "Type the resource group name to confirm: " answer

if [[ "$answer" != "$RESOURCE_GROUP" ]]; then
  echo "Cancelled. Nothing was deleted."
  exit 0
fi

az group delete --name "$RESOURCE_GROUP" --yes --no-wait
echo "Deletion started. It finishes in the background in about 10 minutes."
