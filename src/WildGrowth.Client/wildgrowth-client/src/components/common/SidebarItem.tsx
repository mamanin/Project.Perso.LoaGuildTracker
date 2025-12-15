import { Box, ListItemButton, ListItemIcon, Typography } from '@mui/material';
import { useSelector } from 'react-redux';
import { Link } from 'react-router';
import colorConfig from '@/core/configs/colorConfig';
import type RouteNavModel from '@/core/models/common/RouteNavModel.ts';
import type RouteConfigModelSatisfier from '@/core/models/common/RoutesNamesModel.ts';
import type { RootState } from '@/core/stores/store';

type SidebarItemProps = RouteNavModel & { config: RouteConfigModelSatisfier };

const SidebarItem = (props: SidebarItemProps) => {
  const { isSidebarCollapsed, pageView } = useSelector((state: RootState) => state.appState);
  const isCurrent = pageView === props.state;

  console.log(props.config[props.state]);

  return (
    props.config[props.state] && (
      <ListItemButton
        className={isSidebarCollapsed ? 'flex justify-center' : ''}
        component={Link}
        sx={{
          '&: hover': { backgroundColor: colorConfig.app.backgroundColorLight },
          backgroundColor: isCurrent ? colorConfig.app.backgroundColorLighter : 'unset',
          borderRadius: '0.625rem',
          paddingX: isSidebarCollapsed ? '' : '1rem',
          paddingY: '0.5rem',
        }}
        to={props.config[props.state].path}>
        {isSidebarCollapsed ? (
          <ListItemIcon className={'min-w-0'} sx={{ color: colorConfig.colors.white }}>
            {isCurrent ? props.iconSelected : props.icon}
          </ListItemIcon>
        ) : (
          <Box className={'flex gap-3'}>
            <ListItemIcon sx={{ color: colorConfig.colors.white, minWidth: '2.2rem' }}>
              {isCurrent ? props.iconSelected : props.icon}
            </ListItemIcon>
            <Typography variant='body1'>{props.label}</Typography>
          </Box>
        )}
      </ListItemButton>
    )
  );
};

export default SidebarItem;
