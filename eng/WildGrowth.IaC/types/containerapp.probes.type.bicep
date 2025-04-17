@description('Container App Probes Type')
@export()
type ContainerAppProbesType = {
  @description('Type of the probe')
  type: 'Startup' | 'Liveness' | 'Readiness'

  @description('Path for the probe')
  path: string
}
