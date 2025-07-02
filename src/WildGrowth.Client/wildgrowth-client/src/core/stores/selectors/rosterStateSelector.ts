import { createSelector } from "@reduxjs/toolkit";
import { RootState } from "../store.ts";
import TableContentModel from "../../models/common/TableContentModel.ts";
import CharacterTrackerDisplayModel from "../../models/tracker/CharacterTrackerDisplayModel.ts";
import CharacterTrackerOptionsModel from "../../models/tracker/CharacterTrackerOptionsModel.ts";

const getTrackerData = createSelector(
  [
    (state: RootState) => state.rosterState.tracker,
  ],
  (tracker): TableContentModel<CharacterTrackerDisplayModel, never, CharacterTrackerOptionsModel>[] =>
    !tracker
      ? []
      : ([
        {
          key: tracker.userId,
          data: tracker.characters,
          options: {
            isEditable: true,
            targetedTracker: "character-tracker"
          }
        }
      ])
);

export const rosterStateSelector = {
  getTrackerData
};
