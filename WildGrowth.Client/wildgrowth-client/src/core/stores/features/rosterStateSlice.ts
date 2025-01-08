import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import CharacterDisplayModel from "../../models/roster/CharacterDisplayModel.ts";

type rosterState = {
  rosterCharacters: CharacterDisplayModel[];
};

const initialState: rosterState = {
  rosterCharacters: []
};

export const rosterStateSlice = createSlice({
  name: 'rosterState',
  initialState,
  reducers: {
    setRosterCharacters: (state, action: PayloadAction<CharacterDisplayModel[]>) => {
      state.rosterCharacters = action.payload;
    },
    addRosterCharacter: (state, action: PayloadAction<CharacterDisplayModel>) => {
      state.rosterCharacters = state.rosterCharacters.concat([action.payload]);
    },
    updateRosterCharacter: (state, action: PayloadAction<CharacterDisplayModel>) => {
      state.rosterCharacters = state.rosterCharacters.map((x) => x.id === action.payload.id ? action.payload : x);
    }
  }
});

export const {
  setRosterCharacters,
  addRosterCharacter,
  updateRosterCharacter
} = rosterStateSlice.actions;

export default rosterStateSlice.reducer;
