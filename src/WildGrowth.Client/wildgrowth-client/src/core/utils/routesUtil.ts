import RoutesNamesModel from "../models/common/RoutesNamesModel.ts";
import { routesFeaturesConfig } from "../configs/routesConfig.ts";

export const hasFeature = <
  Base extends keyof RoutesNamesModel,
  Route extends keyof RoutesNamesModel[Base]
>(
  route: [Base, Route],
  feature: string
): boolean =>
  // @ts-expect-error: Partial expected issue
  (routesFeaturesConfig[route[0]]?.[route[1]] ?? [])
    .includes(feature) ?? false;

export const getRoutesSatisfierFromPath = (location: Location):
  [keyof RoutesNamesModel, keyof RoutesNamesModel[keyof RoutesNamesModel]] | undefined =>
  location.pathname.split("/").slice(1, 3)
    .map(x => x.toUpperCase()) as [keyof RoutesNamesModel, keyof RoutesNamesModel[keyof RoutesNamesModel]];
