import { createSelector } from "@reduxjs/toolkit";
import { RootState } from "../store.ts";
import TableContentModel from "../../models/common/TableContentModel.ts";
import CharacterTrackerDisplayModel from "../../models/tracker/CharacterTrackerDisplayModel.ts";
import TrackerBodyItemModel from "../../models/tracker/TrackerBodyItemModel.ts";

const getTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.userTracker,
    (state: RootState) => state.trackerState.guildMemberTrackers ?? []
  ],
  (userTracker, guildMemberTrackers): TableContentModel<TrackerBodyItemModel, CharacterTrackerDisplayModel>[] =>
    !userTracker
      ? []
      : (
        [userTracker, ...guildMemberTrackers]
          .map((tracker, index) => ({
            key: tracker.userId,
            start: {
              pseudo: tracker.pseudo,
              order: tracker.order,
              style: {}
            },
            options: {
              isEditable: index === 0
            },
            data: tracker.characters
          }))
      )
);

export const trackerStateSelector = {
  getTrackerData
};
