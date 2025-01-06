import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import RosterCharacterModel from '../../models/config/RosterCharacterModel.ts';

type rosterState = {
  rosterCharacters: RosterCharacterModel[];
};

const initialState: rosterState = {
  rosterCharacters: []
};

export const rosterStateSlice = createSlice({
  name: 'rosterState',
  initialState,
  reducers: {
    setRosterCharacters: (state, action: PayloadAction<RosterCharacterModel[]>) => {
      state.rosterCharacters = action.payload;
    },
    addCharacter: (state, action: PayloadAction<RosterCharacterModel>) => {
      state.rosterCharacters = state.rosterCharacters.concat([action.payload]);
    },
    updateCharacter: (state, action: PayloadAction<RosterCharacterModel>) => {
      state.rosterCharacters = state.rosterCharacters.map((x) => x.id === action.payload.id ? action.payload : x);
    }
  }
});

export const {
  setRosterCharacters,
  addCharacter,
  updateCharacter
} = rosterStateSlice.actions;

export default rosterStateSlice.reducer;
