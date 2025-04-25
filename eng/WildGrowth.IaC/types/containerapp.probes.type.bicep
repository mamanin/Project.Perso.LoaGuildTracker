@description('Container App Probes Type')
@export()
type ContainerAppProbesType = {
  @description('Type of the probe')
  type: 'StartUp' | 'Liveness' | 'Readiness'

  @description('Path for the probe')
  path: string

  @description('If the probe is public')
  usePublic: bool
}
