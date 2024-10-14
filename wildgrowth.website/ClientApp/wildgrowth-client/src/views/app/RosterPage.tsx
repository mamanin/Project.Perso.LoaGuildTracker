import { Box } from '@mui/material';
import UpsertCharacterCard from '../../components/app/roster/UpsertCharacterCard.tsx';
import CharacterDetailsModel from '../../core/models/roster/CharacterDetailsModel.ts';
import assets from '../../core/assets';

const RosterPage = () => {
  const character: CharacterDetailsModel = {
    id: "id",
    class: "ReaperClass",
    name: "Ekalypso",
    ilvl: "1621",
    img: assets.tmp.loa_class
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
        <UpsertCharacterCard/>
      </Box>
    </Box>
  );
};

export default RosterPage;