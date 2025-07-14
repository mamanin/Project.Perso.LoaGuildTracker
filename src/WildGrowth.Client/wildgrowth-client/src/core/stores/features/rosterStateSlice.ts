import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import CharacterDisplayModel from "../../models/roster/CharacterDisplayModel.ts";

type rosterState = {
  roster: CharacterDisplayModel[];
};

const initialState: rosterState = {
  roster: []
};

export const rosterStateSlice = createSlice({
  name: 'rosterState',
  initialState,
  reducers: {
    setRosterState: (state, action: PayloadAction<CharacterDisplayModel[]>) => {
      state.roster = action.payload;
    },
    addCharacterToRosterState: (state, action: PayloadAction<CharacterDisplayModel>) => {
      state.roster = state.roster.concat([action.payload]);
    },
    updateCharacterInRosterState: (state, action: PayloadAction<CharacterDisplayModel>) => {
      state.roster = state.roster.map((x) => x.id === action.payload.id ? action.payload : x);
    }
  }
});

export const {
  setRosterState,
  addCharacterToRosterState,
  updateCharacterInRosterState
} = rosterStateSlice.actions;

export default rosterStateSlice.reducer;
