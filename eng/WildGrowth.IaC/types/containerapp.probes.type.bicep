@description('Container App Probes Type')
@export()
type ContainerAppProbesType = {
  @description('Type of the probe')
  type: 'StartUp' | 'Liveness' | 'Readiness'

  @description('Path for the probe')
  path: string

  @description('Period in seconds between probe checks')
  period: int
}
