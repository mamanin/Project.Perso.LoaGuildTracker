import { Outlet } from 'react-router-dom';
import { Box } from '@mui/material';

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
