import { Box } from "@mui/material";
import UpsertCharacterCard from "./UpsertCharacterCard.tsx";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { useLayoutEffect, useState } from "react";
import sizeConfig from "../../../core/configs/sizeConfig.ts";

const CharactersList = () => {
  const { rosterCharacters } = useSelector((state: RootState) => state.rosterState);
  const { itemsPerRow, rosterContainerId } = useRenderCharactersList();

  return (
    <Box
      id={rosterContainerId}
      className={'w-full h-fit p-3 flex flex-row flex-wrap gap-2'}
      sx={{
        '& > .item-card': {
          width: `calc((100%/${itemsPerRow}) - 0.5rem)`
        }
      }}>
      
      {
        rosterCharacters.map((character) => (
          <UpsertCharacterCard
            key={character.id}
            characterDetails={character}/>
        ))
      }
      
      <UpsertCharacterCard
        isCreate={true}/>
    </Box>
  );
};

const useRenderCharactersList = () => {
  const [itemsPerRow, setItemsPerRow] = useState<number>(0);
  const rosterContainerId = 'roster-container';

  useLayoutEffect(() => {
    renderItemsPerRow();
    window.addEventListener('resize', renderItemsPerRow);

    return () => window.removeEventListener('resize', renderItemsPerRow);
  }, []);

  const renderItemsPerRow = () => {
    const containerWidth = document.getElementById(rosterContainerId)?.clientWidth ?? 0;
    setItemsPerRow(Math.floor(containerWidth / (sizeConfig.cards.character.minWidth)));
  };
  
  return {
    itemsPerRow,
    rosterContainerId
  }
}

export default CharactersList;
