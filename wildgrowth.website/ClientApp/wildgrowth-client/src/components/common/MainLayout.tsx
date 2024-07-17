import { Box } from '@mui/material';
import { Outlet } from 'react-router-dom';
import Sidebar from './Sidebar.tsx';
import { useSelector } from 'react-redux';
import { RootState } from '../../core/stores/store';
import sizeConfig from '../../core/configs/sizeConfig.ts';
import colorConfig from '../../core/configs/colorConfig.ts';

const MainLayout = () => {
  const { isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  return (
    <Box className={'flex'}>
      <Box
        component="nav"
        className={'flex-shrink-0'}
        sx={{
          width: !isSidebarCollapsed ? sizeConfig.sidebar.width : sizeConfig.sidebar.collapsed.width,
          transitionProperty: 'width',
          transitionDuration: '0.2s'
        }}>
        <Sidebar/>
      </Box>

      <Box
        component="main"
        className={'min-h-screen h-screen overflow-auto p-3 flex-grow-1'}
        sx={{
          width: `calc(100% - ${!isSidebarCollapsed ? sizeConfig.sidebar.width : sizeConfig.sidebar.collapsed.width})`,
          transitionProperty: 'width',
          transitionDuration: '0.2s',
          backgroundColor: colorConfig.app.backgroundColor
        }}>
        <Outlet/>
      </Box>
    </Box>
  );
};

export default MainLayout;