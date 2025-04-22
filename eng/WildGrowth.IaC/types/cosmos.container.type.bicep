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
  indexingPolicy: object?
}
