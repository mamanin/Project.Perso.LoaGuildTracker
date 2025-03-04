import { Box } from '@mui/material';
import CharactersList from "../../components/app/roster/CharactersList.tsx";
import Loader from "../../components/shared/Loader.tsx";
import useFetchRoster from "../../core/hooks/roster/fetchRosterHook.ts";

const RosterPage = () => {
  const { isLoading } = useFetchRoster();

  return (
    <Box className={'h-full overflow-auto'}>
      {
        isLoading
          ? <Loader/>
          : <CharactersList/>
      }
    </Box>
  );
};

export default RosterPage;
