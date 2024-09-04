import TrackChangesOutlinedIcon from '@mui/icons-material/TrackChangesOutlined';
import { RouteType } from '../config.ts';
import TrackerPage from '../../../views/app/TrackerPage.tsx';
import { Navigate } from 'react-router-dom';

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
    path: '/app',
    element: <Navigate to={APP_BASE_ROUTE} replace/>,
    state: 'app'
  }
];

export default AppRoutes;
