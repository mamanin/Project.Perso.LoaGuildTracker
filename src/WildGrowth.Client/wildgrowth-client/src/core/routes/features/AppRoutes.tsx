import type { RouteObject } from 'react-router';
import { routesConfig } from '@/core/configs/routesConfig';
import type RouteHandleModel from '@/core/models/common/RouteHandleModel.ts';
import PreferencesPage from '@/views/app/PreferencesPage';
import RosterPage from '@/views/app/RosterPage';
import TrackerPage from '@/views/app/TrackerPage';

const AppRoutes: RouteObject[] = [
  {
    element: <TrackerPage />,
    handle: { state: 'app-guild-tracker' } satisfies RouteHandleModel,
    index: true,
    path: routesConfig.appRoutes['app-guild-tracker'].path,
  },
  {
    element: <RosterPage />,
    handle: { state: 'app-user-roster' } satisfies RouteHandleModel,
    path: routesConfig.appRoutes['app-user-roster'].path,
  },
  {
    element: <PreferencesPage />,
    handle: { state: 'app-user-preferences' } satisfies RouteHandleModel,
    path: routesConfig.appRoutes['app-user-preferences'].path,
  },
];

export default AppRoutes;
