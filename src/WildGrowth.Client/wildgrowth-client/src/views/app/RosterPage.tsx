import { Box } from '@mui/material';
import Roster from "../../components/features/roster/Roster.tsx";
import useFetchRoster from "../../core/hooks/roster/fetchRosterHook.ts";
import RosterTracker from '../../components/features/roster/RosterTracker.tsx';
import useFetchRosterTracker from "../../core/hooks/roster/fetchRosterTrackerHook.ts";

const RosterPage = () => {
  const { isRosterLoading, isTrackerLoading } = useRosterPage();

  return (
    <Box className={'h-full overflow-auto'}>
      {
        isRosterLoading && <Roster/>
      }
      {
        isTrackerLoading && <RosterTracker/>
      }
    </Box>
  );
};

const useRosterPage = () => {
  const { isLoading: isRosterLoading } = useFetchRoster();
  const { isLoading: isTrackerLoading } = useFetchRosterTracker();

  return {
    isRosterLoading,
    isTrackerLoading
  };
};

export default RosterPage;
