import { Box } from '@mui/material';
import UpsertCharacterCard from '../../components/app/roster/UpsertCharacterCard.tsx';
import CharacterDetailsModel from '../../core/models/roster/CharacterDetailsModel.ts';

const RosterPage = () => {
  const character: CharacterDetailsModel = {
    id: "id",
    class: "Reaper",
    name: "Ekalypso",
    ilvl: "1621",
  };

  return (
    <Box
      className={'w-full h-fit p-3 flex flex-row flex-wrap gap-4 overflow-auto'}>
      <Box className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard characterDetails={character}/>
      </Box>
      <Box  className={'h-fit'} sx={{
        width: 'calc(20% - 1rem)',
      }}>
        <UpsertCharacterCard/>
      </Box>
    </Box>
  );
};

export default RosterPage;