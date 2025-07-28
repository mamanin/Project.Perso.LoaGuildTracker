import { useMutation } from "@tanstack/react-query";
import { snackbarError } from "../../../utils/snackbarUtil.ts";
import TrackerItemModel from "../../../models/tracker/TrackerItemModel.ts";
import useTrackerHandler from "../../../stores/handlers/trackerHandler.ts";
import { characterService } from "../../../services/characterService.ts";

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
