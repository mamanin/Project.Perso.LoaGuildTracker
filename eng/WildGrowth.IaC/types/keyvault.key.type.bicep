@description('Key Vault Key Type')
@export()
type KeyVaultKeyType = {
  @description('Name of the key')
  name: string
  
  @description('Type of the key')
  type: 'EC' | 'EC-HSM' | 'RSA' | 'RSA-HSM'
  
  @description('Size of the key in bits')
  size: 2048 | 3072 | 4096
  
  @description('Key operations allowed for the key')
  ops: ('encrypt' | 'decrypt' | 'sign' | 'verify' | 'wrapKey' | 'unwrapKey')[]
}
