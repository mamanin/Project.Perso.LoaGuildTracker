import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";
import { trackerUtil } from "../../utils/trackerUtil.ts";
import CharacterTrackerUpdatedModel from "../../models/tracker/CharacterTrackerUpdatedModel.ts";

type trackerState = {
  isSelecting: boolean,
  userTracker?: UserTrackerDisplayModel,
  resetTracker?: UserTrackerDisplayModel,
  guildMemberTrackers: UserTrackerDisplayModel[]
};

const initialState: trackerState = {
  isSelecting: false,
  guildMemberTrackers: []
};

export const trackerStateSlice = createSlice({
  name: 'trackerState',
  initialState,
  reducers: {
    setOpenSelector: (state, action: PayloadAction<boolean>) => {
      state.isSelecting = action.payload;
    },
    setUserTracker: (state, action: PayloadAction<UserTrackerDisplayModel | undefined>) => {
      state.userTracker = action.payload;
    },
    setResetTracker: (state, action: PayloadAction<UserTrackerDisplayModel>) => {
      state.resetTracker = action.payload;
    },
    setGuildMemberTrackers: (state, action: PayloadAction<UserTrackerDisplayModel[]>) => {
      state.guildMemberTrackers = action.payload;
    },
    updateCharacterTrackerItem: (state, action: PayloadAction<CharacterTrackerUpdatedModel>) => {
      if (!state.userTracker)
        return;

      trackerUtil.updateTrackerItem(
        action.payload.characterId,
        action.payload.trackerItem,
        (state.userTracker.userId === action.payload.userId)
          ? state.userTracker
          : state.guildMemberTrackers.find(item => item.userId === action.payload.userId)
      );
    },
    updateCharacterResetTrackerItem: (state, action: PayloadAction<CharacterTrackerUpdatedModel>) => {
      if (!state.resetTracker)
        return;

      trackerUtil.updateTrackerItem(action.payload.characterId, action.payload.trackerItem, state.resetTracker);
    }
  }
});


export const {
  setOpenSelector,
  setUserTracker,
  setResetTracker,
  setGuildMemberTrackers,
  updateCharacterTrackerItem,
  updateCharacterResetTrackerItem
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
