using './main.bicep'

param namePrefix = 'newtonhouse'
param githubRepository = 'EMGPRS/insy7315-2026-task-2-staplesarlo'
param appServiceSku = 'B1'
param alertEmail = readEnvironmentVariable('NH_ALERT_EMAIL')
param sqlAdministratorPassword = readEnvironmentVariable('NH_SQL_PASSWORD')
param demoAccountPassword = readEnvironmentVariable('NH_DEMO_PASSWORD', '')
