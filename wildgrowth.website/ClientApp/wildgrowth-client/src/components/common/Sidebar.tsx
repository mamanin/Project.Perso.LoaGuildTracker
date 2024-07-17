import { Box, Container, Drawer, List, ListItemIcon, Stack, Typography } from '@mui/material';
import * as React from 'react';
import sizeConfig from '../../core/configs/sizeConfig';
import colorConfig from '../../core/configs/colorConfig';
import SidebarItem from './SidebarItem';
import { useDispatch, useSelector } from 'react-redux';
import { RootState } from '../../core/stores/store';
import { setIsSidebarCollapsed } from '../../core/stores/features/appStateSlice';
import { Menu, PowerSettingsNewOutlined } from '@mui/icons-material';
import AppRoutes from '../../core/routes/features/AppRoutes.tsx';

const Sidebar = () => {
  const { isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  const dispatch = useDispatch();

  const SwapSidebarCollapsed = () => {
    dispatch(setIsSidebarCollapsed());
  };

  return (
    <Drawer
      variant="permanent"
      className="relative expand"
      sx={{
        width: !isSidebarCollapsed ? sizeConfig.sidebar.width : sizeConfig.sidebar.collapsed.width,
        transitionProperty: 'width',
        transitionDuration: '0.2s',
        flexShrink: 0,
        '& .MuiDrawer-paper': {
          width: !isSidebarCollapsed ? sizeConfig.sidebar.width : sizeConfig.sidebar.collapsed.width,
          transitionProperty: 'width',
          transitionDuration: '0.2s',
          boxSizing: 'border-box',
          borderRight: '0px',
          backgroundColor: colorConfig.app.backgroundColor
        }
      }}>
      <Box
        className="absolute clickable"
        onClick={SwapSidebarCollapsed}
        sx={{
          right: 0,
          transitionProperty: 'left',
          transitionDuration: '0.2s',
          zIndex: 9999
        }}>
        <Menu sx={{ color: colorConfig.colors.white }}/>
      </Box>

      <List disablePadding>
        <Stack
          direction="row"
          className={!isSidebarCollapsed
            ? 'mb-4 mr-5 ml-5 mt-1 object-contain height80px'
            : 'mb-4 mr-1 ml-1 mt-1 object-contain height80px'}
          justifyContent="center">
          {!isSidebarCollapsed ? (
            <img
              src={''}
              className={'mt-6 pr-px pl-px object-contain'}
              alt={'appLogo'}/>
          ) : (
            <img
              src={''}
              className={'mt-6 pr-px pl-px object-contain'}
              width={sizeConfig.sidebar.collapsed.width}
              alt={'collapsedAppLogo'}/>
          )}
        </Stack>
        {
          AppRoutes.map((route, index) => (
            !route.isHidden &&
            <SidebarItem item={route} key={index}/>
          ))
        }
      </List>

      {
        !isSidebarCollapsed &&
        <Container
          className="w-100 px-4 absolute bottom-0">
          <Box
            className="flex flex-row py-3 border-t-2 clickable"
            onClick={() => {
              console.log('todo');
            }}>
            <ListItemIcon sx={{
              minWidth: '35px'
            }}>
              <PowerSettingsNewOutlined sx={{ color: colorConfig.colors.white }}/>
            </ListItemIcon>
            <Typography variant="body1">
              Logout
            </Typography>
          </Box>
        </Container>
      }
    </Drawer>
  );
};

export default Sidebar;
