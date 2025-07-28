import { Box } from '@mui/material';
import RosterView from "../../components/features/roster/RosterView.tsx";
import useFetchRoster from "../../core/hooks/app/roster/fetchRosterHook.ts";
import RosterTrackerTable from '../../components/features/roster/RosterTrackerTable.tsx';
import useFetchRosterTracker from "../../core/hooks/app/roster/fetchRosterTrackerHook.ts";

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
