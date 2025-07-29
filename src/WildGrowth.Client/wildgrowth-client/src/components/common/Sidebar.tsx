import SidebarItem from "@/components/common/SidebarItem.tsx";
import colorConfig from '@/core/configs/colorConfig';
import sizeConfig from '@/core/configs/sizeConfig';
import AppRoutes from '@/core/routes/features/AppRoutes.tsx';
import { RootState } from '@/core/stores/store';
import { Drawer, List } from '@mui/material';
import { useSelector } from 'react-redux';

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
          borderRight: '0',
          backgroundColor: colorConfig.app.backgroundColor,
          boxShadow:
            '2px 4px 4px -1px rgba(0, 0, 0, 0.2),' +
            '4px 4px 5px 0px rgba(0, 0, 0, 0.14),' +
            '1px 6px 10px 0px rgba(0, 0, 0, 0.12)'
        }
      }}>
      <List className={'flex flex-col px-2 gap-1.5'}>
        {
          AppRoutes.map((route, index) => (
            !route.isHidden && <SidebarItem item={route} key={index}/>
          ))
        }
      </List>
    </Drawer>
  );
};

export default Sidebar;
