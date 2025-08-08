import UpsertCharacterCard from "@/components/features/roster/UpsertCharacterCard.tsx";
import sizeConfig from "@/core/configs/sizeConfig.ts";
import useRenderCardList from "@/core/hooks/shared/renderCardListHook.ts";
import { RootState } from "@/core/stores/store.ts";
import { Box } from "@mui/material";
import { useSelector } from "react-redux";

const RosterView = () => {
  const { roster } = useSelector((state: RootState) => state.rosterState);
  const { containerId, itemsPerRow } = useRenderCardList(sizeConfig.cards.character.minWidth);

  return (
    <Box
      id={containerId}
      className={'w-full h-fit flex flex-row flex-wrap gap-2'}
      sx={{
        '& > .item-card': {
          width: `calc((100%/${itemsPerRow}) - 0.5rem)`
        }
      }}>

      {
        roster.map((character) => (
          <UpsertCharacterCard
            cardState="update"
            key={character.id}
            characterDetails={character}/>
        ))
      }

      <UpsertCharacterCard
        cardState="create" />
    </Box>
  );
};

export default RosterView;
