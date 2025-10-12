import { Box } from '@mui/material';
import { Outlet } from 'react-router';

// TODO: create a layout for authentication pages => center block
const AuthLayout = () => {
  return (
    <Box className={'h-full w-full p-3'} component='main'>
      <Outlet />
    </Box>
  );
};

export default AuthLayout;
