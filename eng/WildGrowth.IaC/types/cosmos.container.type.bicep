@description('Cosmos DB Container Type')
@export()
type CosmosContainerType = {
  @description('Name of the container')
  name: string
  
  @description('Partition key for the container')
  partitionKey: string
  
  @description('Max throughput for the container')
  maxThroughput: int
  
  @description('Indexing policy for the container')
  indexingPolicy: IndexingPolicy?
}

@description('Azure Cosmos DB Indexing Policy')
@export()
type IndexingPolicy = {
  @description('Indexing mode - consistent, none')
  indexingMode: 'consistent' | 'none'

  @description('Whether indexing is automatic')
  automatic: bool?
  
  @description('Paths to include in indexing')
  includedPaths: IndexingPath[]
  
  @description('Paths to exclude from indexing')
  excludedPaths: IndexingPath[]
}

@description('Path configuration for indexing policy')
@export()
type IndexingPath = {
  @description('The path to include or exclude from indexing')
  path: string
}
