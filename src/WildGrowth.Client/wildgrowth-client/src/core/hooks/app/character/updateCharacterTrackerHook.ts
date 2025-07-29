import TrackerItemModel from "@/core/models/tracker/TrackerItemModel.ts";
import { characterService } from "@/core/services/characterService.ts";
import useTrackerHandler from "@/core/stores/handlers/trackerHandler.ts";
import { snackbarError } from "@/core/utils/snackbarUtil.ts";
import { useMutation } from "@tanstack/react-query";

const useUpdateCharacterTracker = (characterId: string, targetedTracker: "character-tracker" | "character-reset-tracker") => {
  const { updateCharacterTrackerItem } = useTrackerHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (trackerItem: TrackerItemModel) => ({
      "character-tracker": () => characterService.updateCharacterTracker(characterId, trackerItem),
      "character-reset-tracker": () => characterService.updateCharacterResetTracker(characterId, trackerItem)
    })[targetedTracker](),
    onMutate: (trackerItem: TrackerItemModel) =>
      updateCharacterTrackerItem(characterId, trackerItem),
    onError: () =>
      snackbarError(`Unable to update the tracker value.`)
  });

  return {
    isPending,
    update: mutate
  };
};

export default useUpdateCharacterTracker;
