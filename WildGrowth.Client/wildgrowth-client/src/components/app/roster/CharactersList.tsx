import { Box } from "@mui/material";
import UpsertCharacterCard from "./UpsertCharacterCard.tsx";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import { rosterStateSelector } from "../../../core/stores/selectors/rosterStateSelector.ts";
import { useLayoutEffect, useState } from "react";
import sizeConfig from "../../../core/configs/sizeConfig.ts";

const CharactersList = () => {
  const rosterCharactersDetails = useSelector((state: RootState) => rosterStateSelector.getRosterCharactersDetails(state));
  const [itemsPerRow, setItemsPerRow] = useState<number>(5);
  const rosterContainerId = 'roster-container';

  useLayoutEffect(() => {
    renderItemsPerRow();
    window.addEventListener('resize', renderItemsPerRow);

    return () => window.removeEventListener('resize', renderItemsPerRow);
  }, []);

  const renderItemsPerRow = () => {
    const containerWidth = document.getElementById(rosterContainerId)!.clientWidth;
    setItemsPerRow(Math.floor(containerWidth / (sizeConfig.itemCard.minWidth)));
  };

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
        rosterCharactersDetails.map((character) => (
          <UpsertCharacterCard
            key={character.id}
              characterDetails={character}/>
        ))
      }
      <UpsertCharacterCard
        isRegistration={true}/>
    </Box>
  );
};

export default CharactersList;
