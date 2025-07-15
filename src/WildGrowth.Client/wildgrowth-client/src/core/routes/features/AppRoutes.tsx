import { Group, GroupOutlined, ManageAccounts, ManageAccountsOutlined, TrackChanges, TrackChangesOutlined } from '@mui/icons-material';
import { RouteType } from '../config.ts';
import { Navigate } from 'react-router-dom';
import TrackerPage from '../../../views/app/TrackerPage.tsx';
import RosterPage from '../../../views/app/RosterPage.tsx';
import routesConfig from "../../configs/routesConfig.ts";
import PreferencesPage from "../../../views/app/PreferencesPage.tsx";

const AppRoutes: RouteType[] = [
  {
    index: true,
    path: `/${routesConfig.APP.BASE}/${routesConfig.APP.GUILD.BASE}/${routesConfig.APP.GUILD.TRACKER}`,
    element: <TrackerPage/>,
    state: "guild-tracker",
    sidebarProps: {
      displayText: 'Tracker',
      icon: <TrackChangesOutlined/>,
      iconSelected: <TrackChanges/>
    }
  },
  {
    path: `/${routesConfig.APP.BASE}/${routesConfig.APP.USER.BASE}/${routesConfig.APP.USER.ROSTER}`,
    element: <RosterPage/>,
    state: "user-roster",
    sidebarProps: {
      displayText: 'Roster',
      icon: <GroupOutlined/>,
      iconSelected: <Group/>
    }
  },
  {
    path: `/${routesConfig.APP.BASE}/${routesConfig.APP.USER.BASE}/${routesConfig.APP.USER.PREFERENCES}`,
    element: <PreferencesPage/>,
    state: "user-preferences",
    sidebarProps: {
      displayText: 'Preferences',
      icon: <ManageAccountsOutlined/>,
      iconSelected: <ManageAccounts/>
    }
  },
  {
    path: `/${routesConfig.APP.BASE}`,
    element: <Navigate to={`/${routesConfig.APP.BASE}/${routesConfig.APP.GUILD.BASE}/${routesConfig.APP.GUILD.TRACKER}`} replace/>,
    state: routesConfig.APP.BASE
  }
];

export default AppRoutes;
