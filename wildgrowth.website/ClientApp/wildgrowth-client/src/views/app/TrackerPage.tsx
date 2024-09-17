import { Box } from '@mui/material';
import TrackerTable from '../../components/app/tracker/TrackerTable.tsx';

const TrackerPage = () => {
  return (
    <Box className={'w-full h-full flex justify-center items-center'}>
      <TrackerTable/>
    </Box>
  );
};

export default TrackerPage;