import { Box } from '@mui/material';
import { useEffect, useState } from 'react';
import { characterService } from "../../core/services/characterService.ts";
import CharactersList from "../../components/app/roster/CharactersList.tsx";
import Loader from "../../components/shared/Loader.tsx";
import useRosterHandler from "../../core/stores/handlers/rosterHandler.ts";

const RosterPage = () => {
  const { setCharacters } = useRosterHandler();
  const [isLoading, setIsLoading] = useState<boolean>(true);

  useEffect(() => {
    characterService
      .getRosterCharacters()
      .then(setCharacters)
      .finally(() => setIsLoading(false));

    return () => setIsLoading(true);
  }, []);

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
