// https://learn.microsoft.com/en-us/azure/role-based-access-control/built-in-roles
@description('The built-in sql role definition IDs to assign to the principal')
@export()
var sqlrabcRoles = {
  cosmos: {
    'Cosmos DB Built-in Data Reader': {
      id: '00000000-0000-0000-0000-000000000001'
      description: 'Can read account data in Cosmos DB.'
    }
    'Cosmos DB Built-in Data Contributor': {
      id: '00000000-0000-0000-0000-000000000002'
      description: 'Can read and write account data in Cosmos DB.'
    }
  }
}
