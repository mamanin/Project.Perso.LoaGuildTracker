import { useMutation } from '@tanstack/react-query';
import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';
import { characterService } from '@/core/services/characterService.ts';
import useTrackerHandler from '@/core/stores/handlers/trackerHandler.ts';
import { snackbarError } from '@/core/utils/snackbarUtil.ts';

const useUpdateCharacterTracker = (
  characterId: string,
  targetedTracker: 'character-tracker' | 'character-reset-tracker',
) => {
  const { updateCharacterTrackerItem } = useTrackerHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (trackerItem: TrackerItemModel) =>
      ({
        'character-reset-tracker': () =>
          characterService.updateCharacterResetTracker(characterId, trackerItem),
        'character-tracker': () =>
          characterService.updateCharacterTracker(characterId, trackerItem),
      })[targetedTracker](),
    onError: () => snackbarError(`Unable to update the tracker value.`),
    onMutate: (trackerItem: TrackerItemModel) =>
      updateCharacterTrackerItem(characterId, trackerItem),
  });

  return {
    isPending,
    update: mutate,
  };
};

export default useUpdateCharacterTracker;
