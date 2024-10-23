import { Box } from '@mui/material';
import UpsertCharacterCard from '../../components/app/roster/UpsertCharacterCard.tsx';
import CharacterDetailsModel from '../../core/models/roster/CharacterDetailsModel.ts';
import { useLayoutEffect, useState } from 'react';
import sizeConfig from '../../core/configs/sizeConfig.ts';
import { useSelector } from 'react-redux';
import { RootState } from '@reduxjs/toolkit/query';

const character: CharacterDetailsModel = {
  id: "id",
  class: "ReaperClass",
  name: "Ekalypso",
  ilvl: "1621",
  image: "https://maxmaninsto00.blob.core.windows.net/loa-img/reaper.jpg",
  icon: "https://maxmaninsto00.blob.core.windows.net/loa-img/reaper.svg"
};

const RosterPage = () => {
  const { rosterCharacters } = useSelector((state: RootState) => state.rosterState);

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
        <UpsertCharacterCard characterDetails={character}/>
        <UpsertCharacterCard/>
      </Box>
    </Box>
  );
};

export default RosterPage;