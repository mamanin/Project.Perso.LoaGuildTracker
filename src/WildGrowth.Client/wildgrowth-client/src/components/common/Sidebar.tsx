import { Drawer, List } from '@mui/material';
import { useSelector } from 'react-redux';
import SidebarItem from '@/components/common/SidebarItem.tsx';
import colorConfig from '@/core/configs/colorConfig';
import appNavigation from '@/core/configs/navigationConfig.tsx';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import sizeConfig from '@/core/configs/sizeConfig';
import type { RootState } from '@/core/stores/store';

const Sidebar = () => {
  const { isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  return (
    <Drawer
      className='expand'
      sx={{
        '& .MuiDrawer-paper': {
          backgroundColor: colorConfig.app.backgroundColor,
          borderRight: '0',
          boxShadow:
            '2px 4px 4px -1px rgba(0, 0, 0, 0.2),'
            + '4px 4px 5px 0px rgba(0, 0, 0, 0.14),'
            + '1px 6px 10px 0px rgba(0, 0, 0, 0.12)',
          boxSizing: 'border-box',
          marginTop: sizeConfig.navbar.height,
          width: isSidebarCollapsed ? sizeConfig.sidebar.collapsed.width : sizeConfig.sidebar.width,
        },
        flexShrink: 0,
        width: isSidebarCollapsed ? sizeConfig.sidebar.collapsed.width : sizeConfig.sidebar.width,
      }}
      variant='permanent'>
      <List className={'flex flex-col gap-1.5 px-2'}>
        {appNavigation.map(route => (
          <SidebarItem key={route.state} {...route} config={routesConfig.appRoutes} />
        ))}
      </List>
    </Drawer>
  );
};

export default Sidebar;
