import TrackChangesOutlinedIcon from '@mui/icons-material/TrackChangesOutlined';
import ManageAccountsIcon from '@mui/icons-material/ManageAccounts';
import ManageAccountsOutlinedIcon from '@mui/icons-material/ManageAccountsOutlined';
import { RouteType } from '../config.ts';
import { Navigate } from 'react-router-dom';
import TrackerPage from '../../../views/app/TrackerPage.tsx';
import RosterPage from '../../../views/app/RosterPage.tsx';
import routesConfig from "../../configs/routesConfig.ts";

// TODO: split routes => GuildRoutes / UserRoutes

const AppRoutes: RouteType[] = [
  {
    index: true,
    path: `/${routesConfig.APP.BASE}/${routesConfig.APP.TRACKER}`,
    element: <TrackerPage/>,
    state: routesConfig.APP.TRACKER,
    sidebarProps: {
      displayText: 'Tracker',
      icon: <TrackChangesOutlinedIcon/>,
      iconSelected: <TrackChangesOutlinedIcon/>
    }
  },
  {
    path: `/${routesConfig.APP.BASE}/${routesConfig.APP.ROSTER}`,
    element: <RosterPage/>,
    state: routesConfig.APP.ROSTER,
    sidebarProps: {
      displayText: 'Roster',
      icon: <ManageAccountsOutlinedIcon/>,
      iconSelected: <ManageAccountsIcon/>
    }
  },
  {
    path: `/${routesConfig.APP.BASE}}`,
    element: <Navigate to={`/${routesConfig.APP.BASE}/${routesConfig.APP.TRACKER}`} replace/>,
    state: routesConfig.APP.BASE
  }
];

export default AppRoutes;
