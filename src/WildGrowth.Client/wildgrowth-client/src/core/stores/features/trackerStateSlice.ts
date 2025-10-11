import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import type CharacterTrackerUpdatedModel from '@/core/models/tracker/CharacterTrackerUpdatedModel';
import type UserTrackerDisplayModel from '@/core/models/tracker/UserTrackerDisplayModel.ts';

type trackerState = {
  isSelecting: boolean;
  trackers: UserTrackerDisplayModel[];
};

const initialState: trackerState = {
  isSelecting: false,
  trackers: [],
};

export const trackerStateSlice = createSlice({
  initialState,
  name: 'trackerState',
  reducers: {
    setSelectorState: (state, action: PayloadAction<boolean>) => {
      state.isSelecting = action.payload;
    },
    setTrackersState: (state, action: PayloadAction<UserTrackerDisplayModel[]>) => {
      state.trackers = action.payload;
    },
    updateCharacterTrackerItemState: (
      state,
      action: PayloadAction<CharacterTrackerUpdatedModel>,
    ) => {
      if (state.trackers.length === 0) return;

      const userTrackerIndex = state.trackers.findIndex(
        tracker => tracker.userId === action.payload.userId,
      );

      if (userTrackerIndex === -1) return;

      const characterIndex = state.trackers[userTrackerIndex].characters.findIndex(
        character => character.id === action.payload.characterId,
      );

      if (characterIndex === -1) return;

      const trackerItemIndex = state.trackers[userTrackerIndex].characters[
        characterIndex
      ].tracker.findIndex(item => item.raidType === action.payload.trackerItem.raidType);

      if (trackerItemIndex === -1) {
        state.trackers[userTrackerIndex].characters[characterIndex].tracker.push(
          action.payload.trackerItem,
        );
      } else {
        state.trackers[userTrackerIndex].characters[characterIndex].tracker[trackerItemIndex] =
          action.payload.trackerItem;
      }
    },
  },
});

export const { setSelectorState, setTrackersState, updateCharacterTrackerItemState } =
  trackerStateSlice.actions;

export default trackerStateSlice.reducer;
