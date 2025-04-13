@description('Builds the name of a resource')
@export()
func BuildResourceName(prefix string, ressourceTrigram string, number string) string =>
  '${prefix}${ressourceTrigram}${number}'
