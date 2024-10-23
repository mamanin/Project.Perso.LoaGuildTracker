import { Box } from '@mui/material';
import UpsertCharacterCard from '../../components/app/roster/UpsertCharacterCard.tsx';
import { useLayoutEffect, useState } from 'react';
import sizeConfig from '../../core/configs/sizeConfig.ts';
import { useSelector } from 'react-redux';
import { RootState } from '../../core/stores/store.ts';
import { rosterStateUtil } from '../../core/stores/utils/rosterStateUtil.ts';

const RosterPage = () => {
  const rosterCharactersDetails = useSelector((state: RootState) => rosterStateUtil.getRosterCharacters({
    classes: state.configState.classes,
    rosterCharacters: state.rosterState.rosterCharacters
  }));

  const [itemsPerRow, setItemsPerRow] = useState<number>(5);

  useLayoutEffect(() => {
    renderItemsPerRow();
    window.addEventListener('resize', renderItemsPerRow);

    return () => window.removeEventListener('resize', renderItemsPerRow);
  }, []);

  const renderItemsPerRow = () => {
    const containerWidth = document.getElementById("roster-container").clientWidth;
    setItemsPerRow(Math.floor(containerWidth/(sizeConfig.itemCard.minWidth)));
  }

  return (
    <Box className={'h-full overflow-auto'}>
      <Box
        id={'roster-container'}
        className={'w-full h-fit p-3 flex flex-row flex-wrap gap-2'}
        sx={{
          "& > .item-card": {
            width: `calc((100%/${itemsPerRow}) - 0.5rem)`
          }
        }}>
        {
          rosterCharactersDetails.map((character) => (
            <UpsertCharacterCard characterDetails={character}/>
          ))
        }
        <UpsertCharacterCard/>
      </Box>
    </Box>
  );
};

export default RosterPage;