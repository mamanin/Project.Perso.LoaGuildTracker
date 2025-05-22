import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";
import GuildMemberCharacterTrackerItemModel from "../../models/tracker/GuildMemberCharacterTrackerItemModel.ts";
import TrackerItemModel from "../../models/tracker/TrackerItemModel.ts";
import CharacterTrackerUpdatedEventModel from "../../models/tracker/CharacterTrackerUpdatedEventModel.ts";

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
    updateCharacterTrackerItem: (state, action: PayloadAction<GuildMemberCharacterTrackerItemModel | CharacterTrackerUpdatedEventModel>) => {
      if (!state.userTracker || !state.guildMemberTrackers)
        return;

      if (state.userTracker.userId === action.payload.userId)
        updateTrackerItem(action.payload.characterId, action.payload.trackerItem, state.userTracker);
      else
        updateTrackerItem(action.payload.characterId, action.payload.trackerItem,
          state.guildMemberTrackers.find(item => item.userId === action.payload.userId));
    }
  }
});

const updateTrackerItem = (characterId: string, trackerItem: TrackerItemModel, tracker?: UserTrackerDisplayModel) => {
  if (!tracker)
    return;

  const character = tracker.characters.find((item: any) => item.id === characterId);

  if (!character) return;

  const trackerIndex = character.tracker.findIndex(
    (item: any) => item.raidType === trackerItem.raidType
  );

  if (trackerIndex === -1) {
    character.tracker.push(trackerItem);
  } else {
    character.tracker[trackerIndex] = trackerItem;
  }
};

export const {
  setOpenSelector,
  setUserTracker,
  setGuildMemberTrackers,
  updateCharacterTrackerItem
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
