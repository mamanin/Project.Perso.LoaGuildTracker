import TrackChangesOutlinedIcon from '@mui/icons-material/TrackChangesOutlined';
import { RouteType } from '../config.ts';
import TrackerPage from '../../../views/app/TrackerPage.tsx';

const AppRoutes: RouteType[] = [
  {
    index: true,
    path: "/app/tracker",
    element: <TrackerPage/>,
    state: "tracker",
    sidebarProps: {
      displayText: "Tracker",
      icon: <TrackChangesOutlinedIcon />,
      iconSelected: <TrackChangesOutlinedIcon />
    }
  }
];

export default AppRoutes;
