import { Box } from '@mui/material';
import { Outlet } from 'react-router-dom';

// TODO: create a layout for authentication pages => center block
const AuthLayout = () => {
  return (
    <Box
      component="main"
      className={'w-full h-full p-3'}>
      <Outlet/>
    </Box>
  );
};

export default AuthLayout;
