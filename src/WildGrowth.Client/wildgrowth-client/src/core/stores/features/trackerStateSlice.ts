import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";

type trackerState = {
  isSelecting: boolean,
  userTracker?: UserTrackerDisplayModel,
  guildMemberTrackers?: UserTrackerDisplayModel[],
};

const initialState: trackerState = {
  isSelecting: false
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
    setGuildMemberTrackers: (state, action: PayloadAction<UserTrackerDisplayModel[]>) => {
      state.guildMemberTrackers = action.payload;
    }
  }
});

export const {
  setOpenSelector,
  setUserTracker,
  setGuildMemberTrackers
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
