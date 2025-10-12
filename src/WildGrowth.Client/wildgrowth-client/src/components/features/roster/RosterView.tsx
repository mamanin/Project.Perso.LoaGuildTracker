import { Box } from '@mui/material';
import { useSelector } from 'react-redux';
import UpsertCharacterCard from '@/components/features/roster/UpsertCharacterCard.tsx';
import sizeConfig from '@/core/configs/sizeConfig.ts';
import useRenderCardList from '@/core/hooks/shared/renderCardListHook.ts';
import type { RootState } from '@/core/stores/store.ts';

const RosterView = () => {
  const { roster } = useSelector((state: RootState) => state.rosterState);
  const { containerId, itemsPerRow } = useRenderCardList(sizeConfig.cards.character.minWidth);

  return (
    <Box
      className={'flex h-fit w-full flex-row flex-wrap gap-2'}
      id={containerId}
      sx={{ '& > .form-card': { width: `calc((100%/${itemsPerRow}) - 0.5rem)` } }}>
      {roster.map(character => (
        <UpsertCharacterCard cardState='update' characterDetails={character} key={character.id} />
      ))}

      <UpsertCharacterCard cardState='create' />
    </Box>
  );
};

export default RosterView;
