param location string
param namePrefix string
param suffix string
param tags object
param appSubnetId string
param appInsightsConnectionString string
param logAnalyticsWorkspaceId string
param sqlServerFqdn string
param databaseName string
param sqlAdministratorLogin string

@secure()
param sqlAdministratorPassword string

@secure()
param demoAccountPassword string

param skuName string = 'B1'
param dotnetVersion string = '10.0'
param webAppName string = 'app-${namePrefix}-${suffix}'

var connectionString = 'Server=tcp:${sqlServerFqdn},1433;Initial Catalog=${databaseName};User ID=${sqlAdministratorLogin};Password=${sqlAdministratorPassword};Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;'

var demoAccounts = [
  {
    username: 'admin'
    fullName: 'School Administrator'
    role: 'Admin'
  }
  {
    username: 'teacher'
    fullName: 'Mrs Adams'
    role: 'Teacher'
  }
  {
    username: 'parent'
    fullName: 'Sarah Johnson'
    role: 'Parent'
  }
  {
    username: 'student'
    fullName: 'John Johnson'
    role: 'Student'
  }
]

var seedSettings = empty(demoAccountPassword) ? [] : flatten(map(range(0, length(demoAccounts)), i => [
  {
    name: 'SeedUsers__${i}__Username'
    value: demoAccounts[i].username
  }
  {
    name: 'SeedUsers__${i}__FullName'
    value: demoAccounts[i].fullName
  }
  {
    name: 'SeedUsers__${i}__Role'
    value: demoAccounts[i].role
  }
  {
    name: 'SeedUsers__${i}__Password'
    value: demoAccountPassword
  }
]))

var baseSettings = [
  {
    name: 'ASPNETCORE_ENVIRONMENT'
    value: 'Production'
  }
  {
    name: 'ASPNETCORE_FORWARDEDHEADERS_ENABLED'
    value: 'true'
  }
  {
    name: 'Database__InitializeSchema'
    value: 'true'
  }
  {
    name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
    value: appInsightsConnectionString
  }
  {
    name: 'ApplicationInsightsAgent_EXTENSION_VERSION'
    value: '~3'
  }
  {
    name: 'XDT_MicrosoftApplicationInsights_Mode'
    value: 'recommended'
  }
  {
    name: 'WEBSITE_HEALTHCHECK_MAXPINGFAILURES'
    value: '5'
  }
  {
    name: 'WEBSITE_RUN_FROM_PACKAGE'
    value: '1'
  }
]

resource plan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: 'asp-${namePrefix}'
  location: location
  tags: tags
  kind: 'linux'
  sku: {
    name: skuName
  }
  properties: {
    reserved: true
  }
}

resource site 'Microsoft.Web/sites@2024-04-01' = {
  name: webAppName
  location: location
  tags: tags
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    clientAffinityEnabled: false
    virtualNetworkSubnetId: appSubnetId
    vnetRouteAllEnabled: true
    publicNetworkAccess: 'Enabled'
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|${dotnetVersion}'
      alwaysOn: true
      http20Enabled: true
      minTlsVersion: '1.2'
      scmMinTlsVersion: '1.2'
      ftpsState: 'Disabled'
      healthCheckPath: '/health/live'
      vnetRouteAllEnabled: true
      appSettings: concat(baseSettings, seedSettings)
      connectionStrings: [
        {
          name: 'DBConnection'
          connectionString: connectionString
          type: 'SQLAzure'
        }
      ]
    }
  }
}

resource ftpCredentials 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-04-01' = {
  parent: site
  name: 'ftp'
  properties: {
    allow: false
  }
}

resource scmCredentials 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-04-01' = {
  parent: site
  name: 'scm'
  properties: {
    allow: false
  }
}

resource logs 'Microsoft.Web/sites/config@2024-04-01' = {
  parent: site
  name: 'logs'
  properties: {
    httpLogs: {
      fileSystem: {
        enabled: true
        retentionInDays: 3
        retentionInMb: 35
      }
    }
    applicationLogs: {
      fileSystem: {
        level: 'Warning'
      }
    }
    detailedErrorMessages: {
      enabled: false
    }
    failedRequestsTracing: {
      enabled: false
    }
  }
}

resource siteDiagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: 'send-to-log-analytics'
  scope: site
  properties: {
    workspaceId: logAnalyticsWorkspaceId
    logs: [
      {
        category: 'AppServiceHTTPLogs'
        enabled: true
      }
      {
        category: 'AppServiceConsoleLogs'
        enabled: true
      }
      {
        category: 'AppServiceAppLogs'
        enabled: true
      }
      {
        category: 'AppServicePlatformLogs'
        enabled: true
      }
    ]
    metrics: [
      {
        category: 'AllMetrics'
        enabled: true
      }
    ]
  }
}

output webAppName string = site.name
output webAppId string = site.id
output defaultHostName string = site.properties.defaultHostName
output url string = 'https://${site.properties.defaultHostName}'
output principalId string = site.identity.principalId
