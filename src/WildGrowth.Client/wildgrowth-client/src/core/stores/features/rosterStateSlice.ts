import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import CharacterDisplayModel from "../../models/roster/CharacterDisplayModel.ts";
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";
import CharacterTrackerItemModel from "../../models/tracker/CharacterTrackerItemModel.ts";
import { trackerUtil } from "../../utils/trackerUtil.ts";

type rosterState = {
  roster: CharacterDisplayModel[];
  tracker?: UserTrackerDisplayModel
};

const initialState: rosterState = {
  roster: []
};

export const rosterStateSlice = createSlice({
  name: 'rosterState',
  initialState,
  reducers: {
    setRoster: (state, action: PayloadAction<CharacterDisplayModel[]>) => {
      state.roster = action.payload;
    },
    addCharacterToRoster: (state, action: PayloadAction<CharacterDisplayModel>) => {
      state.roster = state.roster.concat([action.payload]);
    },
    updateCharacterInRoster: (state, action: PayloadAction<CharacterDisplayModel>) => {
      state.roster = state.roster.map((x) => x.id === action.payload.id ? action.payload : x);
    },
    setTracker: (state, action: PayloadAction<UserTrackerDisplayModel | undefined>) => {
      state.tracker = action.payload;
    },
    updateCharacterTrackerItem: (state, action: PayloadAction<CharacterTrackerItemModel>) => {
      if (!state.tracker)
        return;

      trackerUtil.updateTrackerItem(action.payload.characterId, action.payload.trackerItem, state.tracker);
    }
  }
});

export const {
  setRoster,
  addCharacterToRoster,
  updateCharacterInRoster,
  setTracker,
  updateCharacterTrackerItem
} = rosterStateSlice.actions;

export default rosterStateSlice.reducer;
