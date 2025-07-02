import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";
import CharacterTrackerItemModel from "../../models/tracker/CharacterTrackerItemModel.ts";
import CharacterTrackerUpdatedEventModel from "../../models/tracker/CharacterTrackerUpdatedEventModel.ts";
import { trackerUtil } from "../../utils/trackerUtil.ts";

type trackerState = {
  isSelecting: boolean,
  userTracker?: UserTrackerDisplayModel,
  guildMemberTrackers?: UserTrackerDisplayModel[]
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
    updateCharacterTrackerItem: (state, action: PayloadAction<CharacterTrackerItemModel | CharacterTrackerUpdatedEventModel>) => {
      if (!state.userTracker || !state.guildMemberTrackers)
        return;

      if (state.userTracker.userId === action.payload.userId)
        trackerUtil.updateTrackerItem(action.payload.characterId, action.payload.trackerItem, state.userTracker);
      else
        trackerUtil.updateTrackerItem(action.payload.characterId, action.payload.trackerItem,
          state.guildMemberTrackers.find(item => item.userId === action.payload.userId));
    }
  }
});


export const {
  setOpenSelector,
  setUserTracker,
  setGuildMemberTrackers,
  updateCharacterTrackerItem
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
