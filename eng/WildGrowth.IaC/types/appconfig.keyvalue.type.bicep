@description('App Configuration Key Value Type')
@export()
type AppConfigKeyValueType = {
  @description('Name of the key value pair')
  name: string
  
  @description('Value of the key value pair')
  value: string

  @description('Content type of the key value pair')
  contentType:
    | 'application/json' // Used for JSON data
    | 'application/octet-stream' // Used for binary data
    | 'application/vnd.microsoft.appconfig.ff+json;charset=utf-8' // Used for feature flag configuration
    | 'application/vnd.microsoft.appconfig.keyvaultref+json;charset=utf-8' // Used for Key Vault references
    | 'application/xml' // Used for XML data
    | 'text/plain' // Used for plain text data
    | null // Will be set to 'text/plain' by default
}
