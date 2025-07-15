import RoutesNamesModel, { RoutesFeaturesSatisfier } from "../models/common/RoutesNamesModel";

const routesConfig = {
  APP: {
    BASE: "app",
    GUILD: {
      BASE: "guild",
      TRACKER: "tracker"
    },
    USER: {
      BASE: "user",
      ROSTER: "roster",
      PREFERENCES: "preferences"
    }
  },
  AUTH: {
    BASE: "auth",
    LOGIN: "login"
  }
} as const satisfies RoutesNamesModel;

export default routesConfig;

export const routesFeaturesConfig = {
  APP: {
    BASE: [],
    GUILD: {
      BASE: [],
      TRACKER: [
        "navbar:guild-selector"
      ]
    },
    USER: {
      BASE: ["navbar:user-information"],
      ROSTER: [],
      PREFERENCES: []
    }
  },
  AUTH: {
    BASE: [],
    LOGIN: []
  }
} as const satisfies RoutesFeaturesSatisfier<typeof routesConfig>;
