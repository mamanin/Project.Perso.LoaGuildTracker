import { Box } from "@mui/material";
import UpsertCharacterCard from "./UpsertCharacterCard.tsx";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import sizeConfig from "../../../core/configs/sizeConfig.ts";
import useRenderCardList from "../../../core/hooks/shared/renderCardListHook.ts";

const CharactersList = () => {
  const { rosterCharacters } = useSelector((state: RootState) => state.rosterState);
  const { containerId, itemsPerRow } = useRenderCardList(sizeConfig.cards.character.minWidth);

  return (
    <Box
      id={containerId}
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
        isCreationCard={true}/>
    </Box>
  );
};

export default CharactersList;
