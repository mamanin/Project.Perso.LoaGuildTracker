@description('Key Vault Access Policy Type')
@export()
type KeyVaultAccessPolicyType = {
  @description('Object ID of the principal to which the access policy applies')
  objectId: string

  @description('Permissions granted to the principal')
  permissions: {
    @description('Key permissions granted to the principal')
    keys: ('all' | 'get' | 'list' | 'create' | 'update' | 'import' | 'delete')[]?

    @description('Secret permissions granted to the principal')
    secrets: ('all' | 'get' | 'list' | 'set' | 'delete')[]?

    @description('Certificate permissions granted to the principal')
    certificates: ('all' | 'get' | 'list' | 'create' | 'update' | 'delete')[]?
  }
}
