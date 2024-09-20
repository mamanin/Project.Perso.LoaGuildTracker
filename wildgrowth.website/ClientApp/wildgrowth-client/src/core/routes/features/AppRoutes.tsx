import TrackChangesOutlinedIcon from '@mui/icons-material/TrackChangesOutlined';
import ManageAccountsIcon from '@mui/icons-material/ManageAccounts';
import ManageAccountsOutlinedIcon from '@mui/icons-material/ManageAccountsOutlined';
import { RouteType } from '../config.ts';
import { Navigate } from 'react-router-dom';
import TrackerPage from '../../../views/app/TrackerPage.tsx';
import AccountPage from '../../../views/app/AccountPage.tsx';

const APP_BASE_ROUTE = '/app/tracker';

const AppRoutes: RouteType[] = [
  {
    index: true,
    path: APP_BASE_ROUTE,
    element: <TrackerPage/>,
    state: 'tracker',
    sidebarProps: {
      displayText: 'Tracker',
      icon: <TrackChangesOutlinedIcon/>,
      iconSelected: <TrackChangesOutlinedIcon/>
    }
  },
  {
    path: '/app/account',
    element: <AccountPage/>,
    state: 'account',
    sidebarProps: {
      displayText: 'Account',
      icon: <ManageAccountsOutlinedIcon/>,
      iconSelected: <ManageAccountsIcon/>
    }
  },
  {
    path: '/app',
    element: <Navigate to={APP_BASE_ROUTE} replace/>,
    state: 'app'
  }
];

export default AppRoutes;
