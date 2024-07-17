import { Box } from '@mui/material';
import { Outlet } from 'react-router-dom';

const MainLayout = () => {
  return (
    <Box>
      <Box>Test</Box>
      <Outlet/>
    </Box>
  );
};

export default MainLayout;