import { createSelector } from "@reduxjs/toolkit";
import { RootState } from "../store.ts";
import TableContentModel from "../../models/common/TableContentModel.ts";
import CharacterTrackerDisplayModel from "../../models/tracker/CharacterTrackerDisplayModel.ts";
import TrackerBodyItem from "../../models/tracker/TrackerBodyItem.ts";

const getTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.userTracker,
    (state: RootState) => state.trackerState.guildMemberTrackers ?? []
  ],
  (userTracker, guildMemberTrackers): TableContentModel<TrackerBodyItem, CharacterTrackerDisplayModel>[] =>
    !userTracker
      ? []
      : (
        [userTracker, ...guildMemberTrackers]
          .map((tracker) => ({
            key: tracker.userId,
            startItem: {
              pseudo: tracker.pseudo,
              order: tracker.order
            },
            data: tracker.characters,
            style: {}
          }))
      )
);

export const trackerStateSelector = {
  getTrackerData
};
