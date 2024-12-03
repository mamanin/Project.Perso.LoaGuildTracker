import { Box } from '@mui/material';
import UpsertCharacterCard from '../../components/app/roster/UpsertCharacterCard.tsx';
import { useLayoutEffect, useState } from 'react';
import sizeConfig from '../../core/configs/sizeConfig.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../core/stores/store.ts';
import { rosterStateSelector } from '../../core/stores/selectors/rosterStateSelector.ts';

const RosterPage = () => {
  const rosterCharactersDetails = useSelector((state: RootState) => rosterStateSelector.getRosterCharactersDetails(state));

  const [itemsPerRow, setItemsPerRow] = useState<number>(5);

  useLayoutEffect(() => {
    renderItemsPerRow();
    window.addEventListener('resize', renderItemsPerRow);

    return () => window.removeEventListener('resize', renderItemsPerRow);
  }, []);

  const renderItemsPerRow = () => {
    const containerWidth = document.getElementById('roster-container').clientWidth;
    setItemsPerRow(Math.floor(containerWidth / (sizeConfig.itemCard.minWidth)));
  };

  return (
    <Box className={'h-full overflow-auto'}>
      <Box
        id={'roster-container'}
        className={'w-full h-fit p-3 flex flex-row flex-wrap gap-2'}
        sx={{
          '& > .item-card': {
            width: `calc((100%/${itemsPerRow}) - 0.5rem)`
          }
        }}>
        {
          rosterCharactersDetails.map((character) => (
            <UpsertCharacterCard
              key={character.id}
              characterDetails={character}/>
          ))
        }
        {
          rosterCharactersDetails.map((character) => (
            <UpsertCharacterCard
              key={character.id}
              characterDetails={character}/>
          ))
        }
        {
          rosterCharactersDetails.map((character) => (
            <UpsertCharacterCard
              key={character.id}
              characterDetails={character}/>
          ))
        }
        <UpsertCharacterCard/>
      </Box>
    </Box>
  );
};

export default RosterPage;