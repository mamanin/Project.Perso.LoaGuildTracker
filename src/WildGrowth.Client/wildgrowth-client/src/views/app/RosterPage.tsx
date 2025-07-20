import { Box } from '@mui/material';
import RosterView from "../../components/features/roster/RosterView.tsx";
import useFetchRoster from "../../core/hooks/roster/fetchRosterHook.ts";
import RosterTrackerTable from '../../components/features/roster/RosterTrackerTable.tsx';
import useFetchRosterTracker from "../../core/hooks/roster/fetchRosterTrackerHook.ts";

const RosterPage = () => {
  const { isRosterLoading, isTrackerLoading } = useRosterPage();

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

const useRosterPage = () => {
  const { isLoading: isRosterLoading } = useFetchRoster();
  const { isLoading: isTrackerLoading } = useFetchRosterTracker();

  return {
    isRosterLoading,
    isTrackerLoading
  };
};

export default RosterPage;
