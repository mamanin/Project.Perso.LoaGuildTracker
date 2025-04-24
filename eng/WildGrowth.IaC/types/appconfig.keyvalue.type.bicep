@description('App Configuration Key Value Type')
@export()
type AppConfigKeyValueType = {
  @description('Name of the key value pair')
  name: string
  
  @description('Value of the key value pair')
  value: string

  @description('Content type of the key value pair')
  contentType: 
    | 'text/plain' // Used for plain text data
    | 'application/json' // Used for JSON data
    | 'application/xml' // Used for XML data
    | 'application/vnd.microsoft.appconfig.keyvaultref+json' // Used for Key Vault references
    | 'application/vnd.microsoft.appconfig.ff+json' // Used for feature flag configuration
    | 'application/vnd.microsoft.appconfig.kvset+json' // Used for key-value snapshot metadata
    | 'application/octet-stream' // Used for binary data
    | null // Will be set to 'text/plain' by default
}
