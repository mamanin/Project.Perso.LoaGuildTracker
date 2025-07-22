import { createSelector } from "@reduxjs/toolkit";
import { RootState } from "../store.ts";
import TableContentModel from "../../models/common/TableContentModel.ts";
import CharacterTrackerDisplayModel from "../../models/tracker/CharacterTrackerDisplayModel.ts";
import TrackerBodyTableItemModel from "../../models/tracker/TrackerBodyTableItemModel.ts";
import CharacterTrackerOptionsModel from "../../models/tracker/CharacterTrackerOptionsModel.ts";

const getRosterTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.trackers[0]
  ],
  (userTracker): TableContentModel<CharacterTrackerDisplayModel, never, CharacterTrackerOptionsModel>[] =>
    userTracker
      ? [
        {
          key: userTracker.userId,
          data: userTracker.characters,
          options: {
            isEditable: true,
            targetedTracker: "character-tracker"
          }
        }
      ]
      : []
);

const getResetTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.trackers[0]
  ],
  (userResetTracker): TableContentModel<CharacterTrackerDisplayModel, never, CharacterTrackerOptionsModel>[] =>
    userResetTracker
      ? [
        {
          key: userResetTracker.userId,
          data: userResetTracker.characters,
          options: {
            isEditable: true,
            targetedTracker: "character-reset-tracker"
          }
        }
      ]
      : []
);

const getGuildTrackerData = createSelector(
  [
    (state: RootState) => state.trackerState.trackers
  ],
  (trackers): TableContentModel<CharacterTrackerDisplayModel, TrackerBodyTableItemModel, CharacterTrackerOptionsModel>[] =>
    trackers
      .map((item, index) => ({
        key: item.userId,
        data: item.characters,
        start: {
          pseudo: item.pseudo,
          order: item.order,
          style: {}
        },
        options: {
          isEditable: index === 0,
          targetedTracker: "character-tracker"
        }
      }))
);

export const trackerStateSelector = {
  getRosterTrackerData,
  getResetTrackerData,
  getGuildTrackerData
};
