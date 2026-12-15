using 'main.bicep'

// Prostredie dev. Zmeňte hodnoty na vlastné a zmenu commitnite.
// webAppName musí byť globálne jedinečný (iba malé písmená, číslice a pomlčky).
param resourceGroupName = 'rg-fmfi-devops-hovorka'
param webAppName = 'fmfi-devops-hovorka-2026'
param location = 'italynorth'

param tags = {
  course: 'fmfi-devops'
  managedBy: 'bicep'
  environment: 'dev'
  owner: 'Martin Hovorka'
}
