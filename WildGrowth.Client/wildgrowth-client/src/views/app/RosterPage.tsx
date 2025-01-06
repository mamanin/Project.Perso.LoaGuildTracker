import { Box } from '@mui/material';
import { useLayoutEffect, useState } from 'react';
import { useDispatch } from 'react-redux';
import { characterService } from "../../core/services/characterService.ts";
import { setRosterCharacters } from "../../core/stores/features/rosterStateSlice.ts";
import CharactersList from "../../components/app/roster/CharactersList.tsx";
import Loader from "../../components/shared/Loader.tsx";

const RosterPage = () => {
  const [isLoading, setIsLoading] = useState<boolean>(false);

  const dispatch = useDispatch();

  useLayoutEffect(() => {
    characterService
      .getRosterCharacters()
      .then((characters) => dispatch(setRosterCharacters(characters)))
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
