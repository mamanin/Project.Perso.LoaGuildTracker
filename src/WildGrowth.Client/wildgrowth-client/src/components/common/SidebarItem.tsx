import { Box, ListItemButton, ListItemIcon, Typography } from '@mui/material';
import { useSelector } from 'react-redux';
import { Link } from 'react-router-dom';
import colorConfig from '../../core/configs/colorConfig';
import { RootState } from '../../core/stores/store';
import { RouteModel } from '../../core/models/common/RouteModel.ts';

type SidebarItemProps = {
  item: RouteModel;
};

const SidebarItem = ({ item }: SidebarItemProps) => {
  const { pageView, isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  return (
    item.sidebarProps && item.path && (
      <ListItemButton
        component={Link}
        to={item.path}
        className={!isSidebarCollapsed ? '' : 'flex justify-center'}
        sx={{
          '&: hover': {
            backgroundColor: colorConfig.app.backgroundColorLight
          },
          backgroundColor: pageView === item.state ? colorConfig.app.backgroundColorLighter : 'unset',
          paddingY: '0.5rem',
          paddingX: !isSidebarCollapsed ? '1rem' : '',
          borderRadius: '0.625rem'
        }}>
        {
          !isSidebarCollapsed ? (
            <Box className={'flex gap-3'}>
              <ListItemIcon sx={{
                color: colorConfig.colors.white,
                minWidth: '2.2rem'
              }}>
                {pageView === item.state ? item.sidebarProps.iconSelected : item.sidebarProps.icon}
              </ListItemIcon>
              <Typography variant="body1">
                {item.sidebarProps.displayText}
              </Typography>
            </Box>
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
    )
  );
};

export default SidebarItem;
