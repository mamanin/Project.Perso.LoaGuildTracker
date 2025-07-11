import { useMutation } from "@tanstack/react-query";
import { snackbarError } from "../../utils/snackbarUtil.ts";
import TrackerItemModel from "../../models/tracker/TrackerItemModel.ts";
import useTrackerHandler from "../../stores/handlers/trackerHandler.ts";

const useUpdateCharacterTracker = (characterId: string, targetedTracker: "character-tracker" | "character-reset-tracker") => {
  const { updateCharacterTracker, updateCharacterResetTracker } = useTrackerHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (trackerItem: TrackerItemModel) => ({
      "character-tracker": () => updateCharacterTracker(characterId, trackerItem),
      "character-reset-tracker": () => updateCharacterResetTracker(characterId, trackerItem)
    })[targetedTracker](),
    onError: () =>
      snackbarError(`Unable to update the tracker value.`)
  });

  return {
    isPending,
    update: mutate
  };
};

export default useUpdateCharacterTracker;
