import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import type CharacterDisplayModel from '@/core/models/roster/CharacterDisplayModel';

type rosterState = {
  roster: CharacterDisplayModel[];
};

const initialState: rosterState = {
  roster: [],
};

export const rosterStateSlice = createSlice({
  initialState,
  name: 'rosterState',
  reducers: {
    addCharacterToRosterState: (state, action: PayloadAction<CharacterDisplayModel>) => {
      state.roster = state.roster.concat([
        action.payload,
      ]);
    },
    setRosterState: (state, action: PayloadAction<CharacterDisplayModel[]>) => {
      state.roster = action.payload;
    },
    updateCharacterInRosterState: (state, action: PayloadAction<CharacterDisplayModel>) => {
      state.roster = state.roster.map(x => (x.id === action.payload.id ? action.payload : x));
    },
  },
});

export const { setRosterState, addCharacterToRosterState, updateCharacterInRosterState } =
  rosterStateSlice.actions;

export default rosterStateSlice.reducer;
