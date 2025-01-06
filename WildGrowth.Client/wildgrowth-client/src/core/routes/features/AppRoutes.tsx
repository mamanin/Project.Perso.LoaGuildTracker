import TrackChangesOutlinedIcon from '@mui/icons-material/TrackChangesOutlined';
import ManageAccountsIcon from '@mui/icons-material/ManageAccounts';
import ManageAccountsOutlinedIcon from '@mui/icons-material/ManageAccountsOutlined';
import { RouteType } from '../config.ts';
import { Navigate } from 'react-router-dom';
import TrackerPage from '../../../views/app/TrackerPage.tsx';
import RosterPage from '../../../views/app/RosterPage.tsx';
import routesNamesConfig from "../../configs/routesNamesConfig.ts";

const AppRoutes: RouteType[] = [
  {
    index: true,
    path: `/${routesNamesConfig.APP.BASE}/${routesNamesConfig.APP.TRACKER}`,
    element: <TrackerPage/>,
    state: routesNamesConfig.APP.TRACKER,
    sidebarProps: {
      displayText: 'Tracker',
      icon: <TrackChangesOutlinedIcon/>,
      iconSelected: <TrackChangesOutlinedIcon/>
    }
  },
  {
    path: `/${routesNamesConfig.APP.BASE}/${routesNamesConfig.APP.ROSTER}`,
    element: <RosterPage/>,
    state: routesNamesConfig.APP.ROSTER,
    sidebarProps: {
      displayText: 'Roster',
      icon: <ManageAccountsOutlinedIcon/>,
      iconSelected: <ManageAccountsIcon/>
    }
  },
  {
    path: `/${routesNamesConfig.APP.BASE}}`,
    element: <Navigate to={`/${routesNamesConfig.APP.BASE}/${routesNamesConfig.APP.TRACKER}`} replace/>,
    state: routesNamesConfig.APP.BASE
  }
];

export default AppRoutes;
