import RosterTrackerTable from '@/components/features/roster/RosterTrackerTable';
import RosterView from "@/components/features/roster/RosterView.tsx";
import useFetchRoster from "@/core/hooks/app/roster/fetchRosterHook.ts";
import useFetchRosterTracker from "@/core/hooks/app/roster/fetchRosterTrackerHook.ts";
import { Box } from '@mui/material';

const RosterPage = () => {
  const { isLoading: isRosterLoading } = useFetchRoster();
  const { isLoading: isTrackerLoading } = useFetchRosterTracker();

  return (
    <Box className={'w-full h-full p-3 overflow-auto flex flex-col gap-8'}>
      {
        !isRosterLoading && <RosterView/>
      }
      {
        !isTrackerLoading && <RosterTrackerTable/>
      }
    </Box>
  );
};

export default RosterPage;
