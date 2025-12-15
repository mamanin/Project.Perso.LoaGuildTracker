import type RouteConfigModelSatisfier from '@/core/models/common/RoutesNamesModel.ts';

const authRoutes = {
  base: {
    path: '/auth',
  },
  login: {
    path: '/auth/login',
  },
} satisfies RouteConfigModelSatisfier;

const appRoutes = {
  'app-guild-tracker': {
    features: [
      'navbar:guild-selector',
    ],
    path: '/app/guild/tracker',
  },
  'app-user-preferences': {
    path: '/app/user/preferences',
  },
  'app-user-roster': {
    path: '/app/user/roster',
  },
  base: {
    path: '/app',
  },
} satisfies RouteConfigModelSatisfier;

export const routesConfig = {
  appRoutes,
  authRoutes,
};
