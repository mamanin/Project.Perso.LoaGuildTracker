import { useMsal } from '@azure/msal-react';
import { Logout, Menu } from '@mui/icons-material';
import { AppBar, Box } from '@mui/material';
import { useDispatch } from 'react-redux';
import NavbarContentManager from '@/components/common/NavbarContentManager.tsx';
import assets from '@/core/assets';
import colorConfig from '@/core/configs/colorConfig.ts';
import sizeConfig from '@/core/configs/sizeConfig.ts';
import useMsalService from '@/core/hooks/common/msalServiceHook.ts';
import { setIsSidebarCollapsedState } from '@/core/stores/features/appStateSlice.ts';

const Navbar = () => {
  const { instance, logout, swapSidebarCollapsed } = useNavbar();

  return (
    <AppBar
      className={'flex flex-row items-center gap-8 px-5'}
      position='fixed'
      sx={{ backgroundColor: colorConfig.app.backgroundColor, height: sizeConfig.navbar.height }}>
      <Box className='clickable icon-hover-shadow' onClick={swapSidebarCollapsed}>
        <Menu sx={{ color: colorConfig.colors.white }} />
      </Box>

      <img
        alt={'loa_icon'}
        className={'object-contain'}
        src={assets.app.loa_icon}
        style={{ height: `calc(${sizeConfig.navbar.height} - 1.5rem)` }}
      />

      <Box className={'flex-1'} />

      <NavbarContentManager />

      <Box className={'flex-5'} />

      {instance.getActiveAccount() && (
        <Box className='clickable icon-hover-shadow' onClick={logout}>
          <Logout sx={{ color: colorConfig.colors.white }} />
        </Box>
      )}
    </AppBar>
  );
};

const useNavbar = () => {
  const dispatch = useDispatch();
  const { instance } = useMsal();
  const { logout } = useMsalService();

  const swapSidebarCollapsed = () => dispatch(setIsSidebarCollapsedState());

  return { instance, logout, swapSidebarCollapsed };
};

export default Navbar;
