@description('Storage Account Blob Type')
@export()
type StorageAccountBlobType = {
  @description('Name of the blob container')
  name: string

  @description('Access level for the blob container')
  publicAccess: 'None' | 'Blob' | 'Container'
}
