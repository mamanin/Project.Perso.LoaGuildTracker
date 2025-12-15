import {
  Group,
  GroupOutlined,
  ManageAccounts,
  ManageAccountsOutlined,
  TrackChanges,
  TrackChangesOutlined,
} from '@mui/icons-material';
import type RouteNavModel from '@/core/models/common/RouteNavModel.ts';

const appNavigation = [
  {
    icon: <TrackChangesOutlined />,
    iconSelected: <TrackChanges />,
    label: 'Tracker',
    state: 'app-guild-tracker',
  },
  { icon: <GroupOutlined />, iconSelected: <Group />, label: 'Roster', state: 'app-user-roster' },
  {
    icon: <ManageAccountsOutlined />,
    iconSelected: <ManageAccounts />,
    label: 'Preferences',
    state: 'app-user-preferences',
  },
] as const satisfies RouteNavModel[];

export default appNavigation;
