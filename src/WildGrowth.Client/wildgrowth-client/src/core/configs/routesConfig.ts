import RoutesNamesModel, { RoutesSatisfier } from "../models/common/RoutesNamesModel";

const routesConfig = {
  APP: {
    BASE: 'app',
    TRACKER: 'tracker',
    ROSTER: 'roster'
  },
  AUTH: {
    BASE: 'auth',
    LOGIN: 'login'
  }
} as RoutesNamesModel;

export default routesConfig;

// Overkill but it was fun to implement 👍
export const routesFeaturesConfig = {
  APP: {
    TRACKER: [
      "navbar:guild-selector"
    ],
    BASE: [],
    ROSTER: []
  },
  AUTH: {
    BASE: [],
    LOGIN: []
  }
} as const satisfies RoutesSatisfier;
