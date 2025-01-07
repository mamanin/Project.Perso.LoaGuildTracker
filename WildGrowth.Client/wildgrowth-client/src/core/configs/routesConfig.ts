import RoutesNamesModel, { RoutesSatisfier } from "../models/common/RoutesNamesModel";

const routesConfig = Object.freeze({
  APP: {
    BASE: 'app',
    TRACKER: 'tracker',
    ROSTER: 'roster'
  },
  AUTH: {
    BASE: 'auth',
    LOGIN: 'login'
  }
} as RoutesNamesModel);

export default routesConfig;

// Overkill but it was fun to implement :D
const routesFeaturesConfig = Object.freeze({
  APP: {
    TRACKER: [
      "navbar:guild-selector"
    ]
  },
  AUTH: {}
} as const satisfies RoutesSatisfier);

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
