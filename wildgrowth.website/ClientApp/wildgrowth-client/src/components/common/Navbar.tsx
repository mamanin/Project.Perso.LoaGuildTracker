import { AppBar, Box } from '@mui/material';
import sizeConfig from '../../core/configs/sizeConfig.ts';
import colorConfig from '../../core/configs/colorConfig.ts';
import { Logout, Menu } from '@mui/icons-material';
import { useDispatch } from 'react-redux';
import { setIsSidebarCollapsed } from '../../core/stores/features/appStateSlice.ts';
import assets from '../../core/assets';
import { useMsal } from '@azure/msal-react';

const Navbar = () => {
  const { instance } = useMsal();
  const dispatch = useDispatch();

  const SwapSidebarCollapsed = () => {
    dispatch(setIsSidebarCollapsed());
  };

  const InstanceLogOut = () => {
    const logoutRequest = {
      account: instance.getAccountByHomeId(instance.getActiveAccount()!.homeAccountId),
      postLogoutRedirectUri: 'http://localhost:5173'
    };
    instance.logoutRedirect(logoutRequest);
  };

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
        onClick={SwapSidebarCollapsed}>
        <Menu
          sx={{ color: colorConfig.colors.white }}/>
      </Box>

      {/*<img*/}
      {/*  src={assets.app.loa_icon}*/}
      {/*  className={'object-contain'}*/}
      {/*  alt={'loa_icon'}*/}
      {/*  style={{ height: `calc(${sizeConfig.navbar.height} - 25px)` }}*/}
      {/*/>*/}

      <Box className={'flex-1'}/>

      {
        instance.getActiveAccount() && (
          <Box
            className="clickable icon-hover-shadow"
            onClick={InstanceLogOut}>
            <Logout
              sx={{ color: colorConfig.colors.white }}/>
          </Box>
        )
      }
    </AppBar>
  );
};

export default Navbar;
