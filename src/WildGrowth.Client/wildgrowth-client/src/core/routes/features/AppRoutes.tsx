import { Group, GroupOutlined, ManageAccounts, ManageAccountsOutlined, TrackChanges, TrackChangesOutlined } from '@mui/icons-material';
import { RouteModel } from '../../models/common/RouteModel.ts';
import { Navigate } from 'react-router-dom';
import TrackerPage from '../../../views/app/TrackerPage.tsx';
import RosterPage from '../../../views/app/RosterPage.tsx';
import PreferencesPage from "../../../views/app/PreferencesPage.tsx";
import { routesConfig } from '../../configs/routesConfig.ts';

const AppRoutes: RouteModel[] = [
  {
    index: true,
    path: routesConfig.appRoutes["guild-tracker"].path,
    element: <TrackerPage/>,
    state: "guild-tracker",
    sidebarProps: {
      displayText: 'Tracker',
      icon: <TrackChangesOutlined/>,
      iconSelected: <TrackChanges/>
    }
  },
  {
    path: routesConfig.appRoutes["user-roster"].path,
    element: <RosterPage/>,
    state: "user-roster",
    sidebarProps: {
      displayText: 'Roster',
      icon: <GroupOutlined/>,
      iconSelected: <Group/>
    }
  },
  {
    path: routesConfig.appRoutes["user-preferences"].path,
    element: <PreferencesPage/>,
    state: "user-preferences",
    sidebarProps: {
      displayText: 'Preferences',
      icon: <ManageAccountsOutlined/>,
      iconSelected: <ManageAccounts/>
    }
  },
  {
    path: `/app`,
    element: <Navigate to={routesConfig.appRoutes["guild-tracker"].path} replace/>,
    state: 'app-redirect'
  }
];

export default AppRoutes;
