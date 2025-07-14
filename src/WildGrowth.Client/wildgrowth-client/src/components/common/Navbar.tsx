import { AppBar, Box } from '@mui/material';
import sizeConfig from '../../core/configs/sizeConfig.ts';
import colorConfig from '../../core/configs/colorConfig.ts';
import { Logout, Menu } from '@mui/icons-material';
import { useDispatch } from 'react-redux';
import { setIsSidebarCollapsedState } from '../../core/stores/features/appStateSlice.ts';
import { useMsal } from '@azure/msal-react';
import NavbarContentManager from "./NavbarContentManager.tsx";
import useMsalService from "../../core/hooks/common/msalServiceHook.ts";
import assets from "../../core/assets";

const Navbar = () => {
  const { instance, logout, swapSidebarCollapsed } = useNavbar();

  return (
    <AppBar
      position="fixed"
      className={'flex flex-row items-center px-5 gap-8'}
      sx={{
        height: sizeConfig.navbar.height,
        backgroundColor: colorConfig.app.backgroundColor
      }}>
      <Box
        className="clickable icon-hover-shadow"
        onClick={swapSidebarCollapsed}>
        <Menu
          sx={{ color: colorConfig.colors.white }}/>
      </Box>

      <img
        src={assets.app.loa_icon}
        className={'object-contain'}
        alt={'loa_icon'}
        style={{ height: `calc(${sizeConfig.navbar.height} - 1.5rem)` }}
      />

      <Box className={'flex-1'}/>

      <NavbarContentManager/>

      <Box className={'flex-5'}/>

      {
        instance.getActiveAccount() && (
          <Box
            className="clickable icon-hover-shadow"
            onClick={logout}>
            <Logout
              sx={{ color: colorConfig.colors.white }}/>
          </Box>
        )
      }
    </AppBar>
  );
};

const useNavbar = () => {
  const dispatch = useDispatch();
  const { instance } = useMsal();
  const { logout } = useMsalService();

  const swapSidebarCollapsed = () =>
    dispatch(setIsSidebarCollapsedState());

  return {
    swapSidebarCollapsed,
    instance,
    logout
  };
};

export default Navbar;
