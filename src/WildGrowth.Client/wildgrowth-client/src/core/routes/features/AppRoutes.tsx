import {
  Group,
  GroupOutlined,
  ManageAccounts,
  ManageAccountsOutlined,
  TrackChanges,
  TrackChangesOutlined,
} from '@mui/icons-material';
import { Navigate } from 'react-router';
import { routesConfig } from '@/core/configs/routesConfig';
import type { RouteModel } from '@/core/models/common/RouteModel';
import PreferencesPage from '@/views/app/PreferencesPage';
import RosterPage from '@/views/app/RosterPage';
import TrackerPage from '@/views/app/TrackerPage';

const AppRoutes: RouteModel[] = [
  {
    element: <TrackerPage />,
    index: true,
    path: routesConfig.appRoutes['guild-tracker'].path,
    sidebarProps: {
      displayText: 'Tracker',
      icon: <TrackChangesOutlined />,
      iconSelected: <TrackChanges />,
    },
    state: 'guild-tracker',
  },
  {
    element: <RosterPage />,
    path: routesConfig.appRoutes['user-roster'].path,
    sidebarProps: { displayText: 'Roster', icon: <GroupOutlined />, iconSelected: <Group /> },
    state: 'user-roster',
  },
  {
    element: <PreferencesPage />,
    path: routesConfig.appRoutes['user-preferences'].path,
    sidebarProps: {
      displayText: 'Preferences',
      icon: <ManageAccountsOutlined />,
      iconSelected: <ManageAccounts />,
    },
    state: 'user-preferences',
  },
  {
    element: <Navigate replace to={routesConfig.appRoutes['guild-tracker'].path} />,
    path: `/app`,
    state: 'app-redirect',
  },
];

export default AppRoutes;
