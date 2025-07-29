import TrackerItemModel from "@/core/models/tracker/TrackerItemModel.ts";
import UserTrackerDisplayModel from "@/core/models/tracker/UserTrackerDisplayModel.ts";

const updateTrackerItem = (characterId: string, trackerItem: TrackerItemModel, tracker?: UserTrackerDisplayModel) => {
  if (!tracker)
    return;

  const character = tracker.characters.find(
    (item) => item.id === characterId
  );

  if (!character)
    return;

  const trackerIndex = character.tracker.findIndex(
    (item) => item.raidType === trackerItem.raidType
  );

  if (trackerIndex === -1) {
    character.tracker.push(trackerItem);
  } else {
    character.tracker[trackerIndex] = trackerItem;
  }
};

export const trackerUtil = {
  updateTrackerItem
};
