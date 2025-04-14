@description('Cosmos DB Container Type')
@export()
type CosmosContainerType = {
  @description('Name of the container')
  name: string
  
  @description('Partition key for the container')
  partitionKey: string
  
  @description('Throughput for the container')
  throughput: int
  
  @description('Indexing policy for the container')
  indexingPolicy: object?
}
