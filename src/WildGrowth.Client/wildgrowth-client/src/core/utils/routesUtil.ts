import RoutesNamesModel from "../models/common/RoutesNamesModel.ts";
import { routesFeaturesConfig } from "../configs/routesConfig.ts";

export const hasFeature = <
  Base extends keyof typeof routesFeaturesConfig,
  Route extends keyof (typeof routesFeaturesConfig)[Base]
>(
  route: [Base, Route],
  feature: string
): boolean => (routesFeaturesConfig[route[0]][route[1]] as readonly string[]).includes(feature);

export const getRoutesSatisfierFromPath = (location: Location):
  [keyof RoutesNamesModel, keyof RoutesNamesModel[keyof RoutesNamesModel]] | undefined =>
  location.pathname.split("/").slice(1, 3)
    .map(x => x.toUpperCase()) as [keyof RoutesNamesModel, keyof RoutesNamesModel[keyof RoutesNamesModel]];
