import CharacterTrackerUpdatedModel from "@/core/models/tracker/CharacterTrackerUpdatedModel";
import UserTrackerDisplayModel from "@/core/models/tracker/UserTrackerDisplayModel.ts";
import { trackerUtil } from "@/core/utils/trackerUtil.ts";
import { createSlice, PayloadAction } from '@reduxjs/toolkit';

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
    }
  }
});

export const {
  setSelectorState,
  setTrackersState,
  updateCharacterTrackerItemState
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
