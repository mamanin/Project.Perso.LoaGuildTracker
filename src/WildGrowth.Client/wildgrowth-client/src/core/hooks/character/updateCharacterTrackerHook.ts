import { useMutation } from "@tanstack/react-query";
import { characterService } from "../../services/characterService.ts";
import { snackbarError } from "../../utils/snackbarUtil.ts";
import TrackerItemModel from "../../models/tracker/TrackerItemModel.ts";

const useUpdateCharacterTracker = (characterId: string, targetedTracker: "character-tracker" | "character-reset-tracker") => {
  const { isPending, mutate } = useMutation({
    mutationFn: (trackerItem: TrackerItemModel) => ({
      "character-tracker": characterService.updateCharacterTracker(characterId, trackerItem),
      "character-reset-tracker": characterService.updateCharacterResetTracker(characterId, trackerItem)
    })[targetedTracker],
    onError: () =>
      snackbarError(`TODO.`) // TODO
  });

  return {
    isPending,
    update: mutate
  };
};

export default useUpdateCharacterTracker;
