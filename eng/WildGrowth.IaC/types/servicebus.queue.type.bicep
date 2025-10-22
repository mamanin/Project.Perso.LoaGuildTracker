@description('Service Bus Queue Type')
@export()
type ServiceBusQueueType = {
  @description('Name of the queue')
  name: string

  @description('Maximum delivery count for messages in the queue before they are dead-lettered')
  maxDeliveryCount: int?
}
