@description('Container App Probes Type')
@export()
type ContainerAppProbesType = {
  @description('Type of the probe')
  type: string
  
  @description('Path for the probe')
  path: string
}
