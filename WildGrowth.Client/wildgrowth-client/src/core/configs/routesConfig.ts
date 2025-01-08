import RoutesNamesModel, { RoutesSatisfier } from "../models/common/RoutesNamesModel";

const routesConfig = Object.freeze({
  APP: {
    BASE: 'app',
    TRACKER: 'tracker',
    ROSTER: 'roster'
  },
  AUTH: {
    BASE: 'auth',
    LOGIN: 'login',
    REGISTER: 'register'
  }
} as RoutesNamesModel);

export default routesConfig;

// Overkill but it was fun to implement 👍
export const routesFeaturesConfig = Object.freeze({
  APP: {
    TRACKER: [
      "navbar:guild-selector"
    ]
  },
  AUTH: {}
} as const satisfies RoutesSatisfier);
