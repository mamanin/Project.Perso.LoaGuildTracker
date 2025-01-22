import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";
import UserCharacterTrackerItemModel from "../../models/tracker/UserCharacterTrackerItemModel.ts";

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
    },
    setUserCharacterTrackerItem: (state, action: PayloadAction<UserCharacterTrackerItemModel>) => {
      const index = state.userTracker!.characters.findIndex(item => item.id === action.payload.characterId);

      if (index === -1)
        return;

      const trackerIndex = state.userTracker!.characters[index].tracker.findIndex(item => item.raidType === action.payload.trackerItem.raidType);

      if (trackerIndex === -1)
        return;

      state.userTracker!.characters[index].tracker[trackerIndex] = action.payload.trackerItem;
    }
  }
});

export const {
  setOpenSelector,
  setUserTracker,
  setGuildMemberTrackers,
  setUserCharacterTrackerItem
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
