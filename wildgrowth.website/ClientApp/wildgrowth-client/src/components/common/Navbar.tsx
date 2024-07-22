import { AppBar, Box } from '@mui/material';
import sizeConfig from '../../core/configs/sizeConfig.ts';
import colorConfig from '../../core/configs/colorConfig.ts';
import { Menu } from '@mui/icons-material';
import * as React from 'react';
import { useDispatch } from 'react-redux';
import { setIsSidebarCollapsed } from '../../core/stores/features/appStateSlice.ts';

const Navbar = () => {
  const dispatch = useDispatch();

  const SwapSidebarCollapsed = () => {
    dispatch(setIsSidebarCollapsed());
  };

  return (
    <AppBar
      position="fixed"
      className={'flex flex-row items-center px-5 gap-4'}
      sx={{
        height: sizeConfig.navbar.height,
        backgroundColor: colorConfig.app.backgroundColor

      }}>
      <Box
        className="clickable"
        onClick={SwapSidebarCollapsed}>
        <Menu sx={{ color: colorConfig.colors.white }}/>
      </Box>
      Test
    </AppBar>
  );
};

export default Navbar;
