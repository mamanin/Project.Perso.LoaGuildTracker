import ConfigurationProvider from "@/components/common/ConfigurationProvider.tsx";
import Navbar from "@/components/common/Navbar.tsx";
import Sidebar from "@/components/common/Sidebar.tsx";
import colorConfig from '@/core/configs/colorConfig.ts';
import sizeConfig from '@/core/configs/sizeConfig.ts';
import { RootState } from '@/core/stores/store';
import { Box } from '@mui/material';
import { useSelector } from 'react-redux';
import { Outlet } from 'react-router-dom';

const MainLayout = () => {
  const { isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  return (
    <ConfigurationProvider>
      <Box
        className={'flex overflow-hidden h-screen'}>
        <Navbar/>

        <Box
          component="nav"
          className={'flex-shrink-0'}
          sx={{
            marginTop: sizeConfig.navbar.height,
            width: !isSidebarCollapsed ? sizeConfig.sidebar.width : sizeConfig.sidebar.collapsed.width
          }}>
          <Sidebar/>
        </Box>

        <Box
          component="main"
          className={'flex-grow-1'}
          sx={{
            marginTop: sizeConfig.navbar.height,
            height: `calc(100% - ${sizeConfig.navbar.height})`,
            width: `calc(100% - ${
              !isSidebarCollapsed
                ? sizeConfig.sidebar.width
                : sizeConfig.sidebar.collapsed.width
            })`,
            backgroundColor: colorConfig.app.backgroundColor
          }}>
          <Outlet/>
        </Box>
      </Box>
    </ConfigurationProvider>
  );
};

export default MainLayout;
