import { createSelector } from "@reduxjs/toolkit";
import { RootState } from "../store.ts";
import TableContentModel from "../../models/common/TableContentModel.ts";
import CharacterTrackerDisplayModel from "../../models/tracker/CharacterTrackerDisplayModel.ts";
import TrackerBodyItemModel from "../../models/tracker/TrackerBodyItemModel.ts";
import CharacterTrackerOptionsModel from "../../models/tracker/CharacterTrackerOptionsModel.ts";

const getTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.userTracker,
    (state: RootState) => state.trackerState.guildMemberTrackers ?? []
  ],
  (userTracker, guildMemberTrackers): TableContentModel<CharacterTrackerDisplayModel, TrackerBodyItemModel, CharacterTrackerOptionsModel>[] =>
    !userTracker
      ? []
      : (
        [userTracker, ...guildMemberTrackers]
          .map((tracker, index) => ({
            key: tracker.userId,
            data: tracker.characters,
            start: {
              pseudo: tracker.pseudo,
              order: tracker.order,
              style: {}
            },
            options: {
              isEditable: index === 0,
              targetedTracker: "character-tracker"
            }
          }))
      )
);

export const trackerStateSelector = {
  getTrackerData
};
