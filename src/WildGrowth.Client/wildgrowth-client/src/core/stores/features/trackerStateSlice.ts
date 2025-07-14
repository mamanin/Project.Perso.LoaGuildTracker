import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";
import { trackerUtil } from "../../utils/trackerUtil.ts";
import CharacterTrackerUpdatedModel from "../../models/tracker/CharacterTrackerUpdatedModel.ts";

type trackerState = {
  isSelecting: boolean,
  trackers: UserTrackerDisplayModel[]
};

const initialState: trackerState = {
  isSelecting: false,
  trackers: []
};

export const trackerStateSlice = createSlice({
  name: 'trackerState',
  initialState,
  reducers: {
    setSelectorState: (state, action: PayloadAction<boolean>) => {
      state.isSelecting = action.payload;
    },
    setTrackersState: (state, action: PayloadAction<UserTrackerDisplayModel[]>) => {
      state.trackers = action.payload;
    },
    updateCharacterTrackerItemState: (state, action: PayloadAction<CharacterTrackerUpdatedModel>) => {
      if (state.trackers.length === 0)
        return;

      trackerUtil.updateTrackerItem(
        action.payload.characterId,
        action.payload.trackerItem,
        state.trackers.find(item => item.userId === action.payload.userId)
      );
    },
  }
});


export const {
  setSelectorState,
  setTrackersState,
  updateCharacterTrackerItemState
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
