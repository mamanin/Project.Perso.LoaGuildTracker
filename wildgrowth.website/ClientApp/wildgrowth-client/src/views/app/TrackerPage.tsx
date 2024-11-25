import { Box } from '@mui/material';
import TrackerTable from '../../components/app/tracker/TrackerTable.tsx';
import { useSelector } from 'react-redux';
import { RootState } from '../../core/stores/store.ts';

const TrackerPage = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);

  return (
    <Box
      className={'w-full h-full p-3'}
      sx={{
        overflow: isSelecting.payload ? 'visible' : 'auto'
      }}>
      <TrackerTable/>
    </Box>
  );
};

export default TrackerPage;