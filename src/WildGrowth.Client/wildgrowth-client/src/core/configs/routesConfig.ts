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
  base: {
    path: '/app',
  },
  'guild-tracker': {
    features: [
      'navbar:guild-selector',
    ],
    path: '/app/guild/tracker',
  },
  'user-preferences': {
    path: '/app/user/preferences',
  },
  'user-roster': {
    path: '/app/user/roster',
  },
} satisfies RouteConfigModelSatisfier;

export const routesConfig = {
  appRoutes,
  authRoutes,
};
