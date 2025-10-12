import { Box, ListItemButton, ListItemIcon, Typography } from '@mui/material';
import { useSelector } from 'react-redux';
import { Link } from 'react-router';
import colorConfig from '@/core/configs/colorConfig';
import type { RouteModel } from '@/core/models/common/RouteModel.ts';
import type { RootState } from '@/core/stores/store';

type SidebarItemProps = { item: RouteModel };

const SidebarItem = ({ item }: SidebarItemProps) => {
  const { pageView, isSidebarCollapsed } = useSelector((state: RootState) => state.appState);

  return (
    item.sidebarProps
    && item.path && (
      <ListItemButton
        className={!isSidebarCollapsed ? '' : 'flex justify-center'}
        component={Link}
        sx={{
          '&: hover': { backgroundColor: colorConfig.app.backgroundColorLight },
          backgroundColor:
            pageView === item.state ? colorConfig.app.backgroundColorLighter : 'unset',
          borderRadius: '0.625rem',
          paddingX: !isSidebarCollapsed ? '1rem' : '',
          paddingY: '0.5rem',
        }}
        to={item.path}>
        {!isSidebarCollapsed ? (
          <Box className={'flex gap-3'}>
            <ListItemIcon sx={{ color: colorConfig.colors.white, minWidth: '2.2rem' }}>
              {pageView === item.state ? item.sidebarProps.iconSelected : item.sidebarProps.icon}
            </ListItemIcon>
            <Typography variant='body1'>{item.sidebarProps.displayText}</Typography>
          </Box>
        ) : (
          <ListItemIcon className={'min-w-0'} sx={{ color: colorConfig.colors.white }}>
            {pageView === item.state ? item.sidebarProps.iconSelected : item.sidebarProps.icon}
          </ListItemIcon>
        )}
      </ListItemButton>
    )
  );
};

export default SidebarItem;
