import { Box } from '@mui/material';
import RosterTrackerTable from '@/components/features/roster/RosterTrackerTable';
import RosterView from '@/components/features/roster/RosterView.tsx';
import useFetchRoster from '@/core/hooks/app/roster/fetchRosterHook.ts';
import useFetchRosterTracker from '@/core/hooks/app/roster/fetchRosterTrackerHook.ts';

const RosterPage = () => {
  const { isLoading: isRosterLoading } = useFetchRoster();
  const { isLoading: isTrackerLoading } = useFetchRosterTracker();

  return (
    <Box className={'flex h-full w-full flex-col gap-8 overflow-auto p-3'}>
      {!isRosterLoading && <RosterView />}
      {!isTrackerLoading && <RosterTrackerTable />}
    </Box>
  );
};

export default RosterPage;
