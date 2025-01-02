import TrackChangesOutlinedIcon from '@mui/icons-material/TrackChangesOutlined';
import ManageAccountsIcon from '@mui/icons-material/ManageAccounts';
import ManageAccountsOutlinedIcon from '@mui/icons-material/ManageAccountsOutlined';
import { RouteType } from '../config.ts';
import { Navigate } from 'react-router-dom';
import TrackerPage from '../../../views/app/TrackerPage.tsx';
import RosterPage from '../../../views/app/RosterPage.tsx';

export const APP_BASE_PATH = '/app';
export const APP_MAIN_PATH = `${APP_BASE_PATH}/tracker`;

const AppRoutes: RouteType[] = [
  {
    index: true,
    path: APP_MAIN_PATH,
    element: <TrackerPage/>,
    state: 'tracker',
    sidebarProps: {
      displayText: 'Tracker',
      icon: <TrackChangesOutlinedIcon/>,
      iconSelected: <TrackChangesOutlinedIcon/>
    }
  },
  {
    path: '/app/roster',
    element: <RosterPage/>,
    state: 'roster',
    sidebarProps: {
      displayText: 'Roster',
      icon: <ManageAccountsOutlinedIcon/>,
      iconSelected: <ManageAccountsIcon/>
    }
  },
  {
    path: '/app',
    element: <Navigate to={APP_MAIN_PATH} replace/>,
    state: 'app'
  }
];

export default AppRoutes;
