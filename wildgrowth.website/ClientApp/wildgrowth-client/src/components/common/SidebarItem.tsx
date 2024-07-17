import { ListItemButton, ListItemIcon, Typography } from '@mui/material';
import { useSelector } from 'react-redux';
import { Link } from 'react-router-dom';
import colorConfig from '../../core/configs/colorConfig';
import { RootState } from '../../core/stores/store';
import { RouteType } from '../../core/routes/config';

type SidebarItemProps = {
  item: RouteType;
};

const SidebarItem = ({ item }: SidebarItemProps) => {
  const { pageView, isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  return (
    item.sidebarProps && item.path ? (
      <ListItemButton
        component={Link}
        to={item.path}
        className={!isSidebarCollapsed ? '' : 'flex justify-center'}
        sx={{
          '&: hover': {
            backgroundColor: colorConfig.sidebar.hoverBg
          },
          backgroundColor: pageView === item.state ? colorConfig.sidebar.activeBg : 'unset',
          paddingY: '8px',
          paddingX: !isSidebarCollapsed ? '16px' : ''
        }}
      >
        {
          !isSidebarCollapsed ? (
            <>
              <ListItemIcon sx={{
                color: colorConfig.colors.white,
                minWidth: '35px'
              }}>
                {pageView === item.state ? item.sidebarProps.iconSelected : item.sidebarProps.icon}
              </ListItemIcon>
              <Typography variant="body1">
                {item.sidebarProps.displayText}
              </Typography>
            </>
          ) : (
            <ListItemIcon
              className={'min-w-0'}
              sx={{
                color: colorConfig.colors.white
              }}>
              {pageView === item.state ? item.sidebarProps.iconSelected : item.sidebarProps.icon}
            </ListItemIcon>
          )
        }
      </ListItemButton>
    ) : null
  );
};

export default SidebarItem;
