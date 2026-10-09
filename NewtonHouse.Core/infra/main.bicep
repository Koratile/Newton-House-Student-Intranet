targetScope = 'resourceGroup'

@description('Azure region for all resources. Defaults to the resource group region.')
param location string = resourceGroup().location

@description('Short lowercase name used in every resource name.')
@minLength(3)
@maxLength(12)
param namePrefix string = 'newtonhouse'

@description('Email address that receives uptime and error alerts.')
param alertEmail string

@description('GitHub repository allowed to deploy, in owner/name form.')
param githubRepository string = 'EMGPRS/insy7315-2026-task-2-staplesarlo'

@description('SQL administrator login name.')
param sqlAdministratorLogin string = 'nhsqladmin'

@description('SQL administrator password. Never stored in the repository.')
@secure()
param sqlAdministratorPassword string

@description('Password for the four demo accounts (admin, teacher, parent, student). Leave empty to skip creating them.')
@secure()
param demoAccountPassword string = ''

@description('App Service plan size. B1 is the smallest tier that supports VNet integration and Always On.')
@allowed([
  'B1'
  'B2'
  'S1'
  'P0v3'
])
param appServiceSku string = 'B1'

var suffix = take(uniqueString(resourceGroup().id), 6)

var tags = {
  project: 'NewtonHouse'
  module: 'INSY7315'
  environment: 'production'
  owner: 'Group16'
}

module network 'modules/network.bicep' = {
  name: 'network'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
  }
}

module monitoring 'modules/monitoring-base.bicep' = {
  name: 'monitoring'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
  }
}

module sql 'modules/sql.bicep' = {
  name: 'sql'
  params: {
    location: location
    namePrefix: namePrefix
    suffix: suffix
    tags: tags
    vnetId: network.outputs.vnetId
    privateEndpointSubnetId: network.outputs.privateEndpointSubnetId
    logAnalyticsWorkspaceId: monitoring.outputs.workspaceId
    administratorLogin: sqlAdministratorLogin
    administratorPassword: sqlAdministratorPassword
  }
}

module app 'modules/app.bicep' = {
  name: 'app'
  params: {
    location: location
    namePrefix: namePrefix
    suffix: suffix
    tags: tags
    skuName: appServiceSku
    appSubnetId: network.outputs.appSubnetId
    appInsightsConnectionString: monitoring.outputs.appInsightsConnectionString
    logAnalyticsWorkspaceId: monitoring.outputs.workspaceId
    sqlServerFqdn: sql.outputs.serverFqdn
    databaseName: sql.outputs.databaseName
    sqlAdministratorLogin: sqlAdministratorLogin
    sqlAdministratorPassword: sqlAdministratorPassword
    demoAccountPassword: demoAccountPassword
  }
}

module alerts 'modules/alerts.bicep' = {
  name: 'alerts'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
    appInsightsId: monitoring.outputs.appInsightsId
    appInsightsName: monitoring.outputs.appInsightsName
    webAppId: app.outputs.webAppId
    healthUrl: '${app.outputs.url}/health'
    alertEmail: alertEmail
  }
}

module githubIdentity 'modules/github-identity.bicep' = {
  name: 'github-identity'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
    webAppName: app.outputs.webAppName
    githubRepository: githubRepository
  }
}

output webAppName string = app.outputs.webAppName
output siteUrl string = app.outputs.url
output healthUrl string = '${app.outputs.url}/health'
output sqlServerName string = sql.outputs.serverName
output appInsightsName string = monitoring.outputs.appInsightsName
output githubClientId string = githubIdentity.outputs.clientId
output tenantId string = tenant().tenantId
output subscriptionId string = subscription().subscriptionId
