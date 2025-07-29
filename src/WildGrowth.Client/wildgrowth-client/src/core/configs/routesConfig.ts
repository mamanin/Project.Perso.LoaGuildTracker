import RouteConfigModelSatisfier from "@/core/models/common/RoutesNamesModel.ts";

const authRoutes = {
  base: {
    path: "/auth"
  },
  "login": {
    path: "/auth/login"
  }
} satisfies RouteConfigModelSatisfier;

const appRoutes = {
  base: {
    path: "/app"
  },
  "guild-tracker": {
    path: "/app/guild/tracker",
    features: ["navbar:guild-selector"]
  },
  "user-roster": {
    path: "/app/user/roster"
  },
  "user-preferences": {
    path: "/app/user/preferences"
  }
} satisfies RouteConfigModelSatisfier;

export const routesConfig = {
  authRoutes,
  appRoutes
};
