import { Box } from '@mui/material';
import { useSelector } from 'react-redux';
import { Outlet } from 'react-router';
import ConfigurationProvider from '@/components/common/ConfigurationProvider.tsx';
import Navbar from '@/components/common/Navbar.tsx';
import Sidebar from '@/components/common/Sidebar.tsx';
import colorConfig from '@/core/configs/colorConfig.ts';
import sizeConfig from '@/core/configs/sizeConfig.ts';
import type { RootState } from '@/core/stores/store';

const MainLayout = () => {
  const { isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  return (
    <ConfigurationProvider>
      <Box className={'flex h-screen overflow-hidden'}>
        <Navbar />

        <Box
          className={'flex-shrink-0'}
          component='nav'
          sx={{
            marginTop: sizeConfig.navbar.height,
            width: !isSidebarCollapsed
              ? sizeConfig.sidebar.width
              : sizeConfig.sidebar.collapsed.width,
          }}>
          <Sidebar />
        </Box>

        <Box
          className={'flex-grow-1'}
          component='main'
          sx={{
            backgroundColor: colorConfig.app.backgroundColor,
            height: `calc(100% - ${sizeConfig.navbar.height})`,
            marginTop: sizeConfig.navbar.height,
            width: `calc(100% - ${
              !isSidebarCollapsed ? sizeConfig.sidebar.width : sizeConfig.sidebar.collapsed.width
            })`,
          }}>
          <Outlet />
        </Box>
      </Box>
    </ConfigurationProvider>
  );
};

export default MainLayout;
