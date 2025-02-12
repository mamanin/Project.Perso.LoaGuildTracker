import { Box } from '@mui/material';
import CharactersList from "../../components/app/roster/CharactersList.tsx";
import Loader from "../../components/shared/Loader.tsx";
import useFetchRoster from "../../core/hooks/roster/fetchRosterHook.ts";
import { useEffect } from "react";

const RosterPage = () => {
  const { isLoading } = useRosterPage();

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

const useRosterPage = () => {
  const { isLoading, fetchRoster } = useFetchRoster();

  useEffect(fetchRoster, [fetchRoster]);

  return {
    isLoading
  };
};

export default RosterPage;
