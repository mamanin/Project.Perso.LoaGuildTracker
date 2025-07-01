import { Box } from '@mui/material';
import Roster from "../../components/features/roster/Roster.tsx";
import Loader from "../../components/shared/Loader.tsx";
import useFetchRoster from "../../core/hooks/roster/fetchRosterHook.ts";

const RosterPage = () => {
  const { isLoading } = useFetchRoster();

  return (
    <Box className={'h-full overflow-auto'}>
      {
        isLoading
          ? <Loader/>
          : <Roster/>
      }
    </Box>
  );
};

export default RosterPage;
