import { Drawer, List } from '@mui/material';
import * as React from 'react';
import sizeConfig from '../../core/configs/sizeConfig';
import colorConfig from '../../core/configs/colorConfig';
import SidebarItem from './SidebarItem';
import { useSelector } from 'react-redux';
import { RootState } from '../../core/stores/store';
import AppRoutes from '../../core/routes/features/AppRoutes.tsx';

const Sidebar = () => {
  const { isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  return (
    <Drawer
      variant="permanent"
      className="expand"
      sx={{
        width: !isSidebarCollapsed ? sizeConfig.sidebar.width : sizeConfig.sidebar.collapsed.width,
        flexShrink: 0,
        '& .MuiDrawer-paper': {
          marginTop: sizeConfig.navbar.height,
          width: !isSidebarCollapsed ? sizeConfig.sidebar.width : sizeConfig.sidebar.collapsed.width,
          boxSizing: 'border-box',
          borderRight: '0px',
          backgroundColor: colorConfig.app.backgroundColor
        }
      }}>
      <List className={'px-2'}>
        {
          AppRoutes.map((route, index) => (
            !route.isHidden &&
            <SidebarItem item={route} key={index}/>
          ))
        }
      </List>
    </Drawer>
  );
};

export default Sidebar;
