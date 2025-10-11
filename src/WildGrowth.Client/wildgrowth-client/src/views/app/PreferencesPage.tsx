import { Box } from '@mui/material';
import ResetTrackerTable from '@/components/features/preferences/ResetTrackerTable';
import useFetchResetTracker from '@/core/hooks/app/preferences/fetchResetTrackerHook.ts';

const PreferencesPage = () => {
  const { isLoading: isTrackerLoading } = useFetchResetTracker();

  return (
    <Box className={'flex h-full w-full flex-col gap-8 overflow-auto p-3'}>
      {!isTrackerLoading && <ResetTrackerTable />}
    </Box>
  );
};

export default PreferencesPage;
