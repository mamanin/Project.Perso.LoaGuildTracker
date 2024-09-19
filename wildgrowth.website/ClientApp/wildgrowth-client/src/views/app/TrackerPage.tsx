import { Box } from '@mui/material';
import TrackerTable from '../../components/app/tracker/TrackerTable.tsx';
import { useSelector } from 'react-redux';
import { RootState } from '../../core/stores/store.ts';
import TrackerPieSelectorManager from '../../components/app/tracker/TrackerPieSelectorManager.tsx';

const TrackerPage = () => {
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);

  return (
    <Box
      className={'w-full h-full p-3'}
      sx={{
        overflow: 'auto'
      }}>
      {/*<TrackerTable/>*/}
      <TrackerPieSelectorManager/>
    </Box>
  );
};

export default TrackerPage;