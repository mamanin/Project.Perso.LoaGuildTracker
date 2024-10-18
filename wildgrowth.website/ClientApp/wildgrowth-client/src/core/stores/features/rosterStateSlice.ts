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
      state.bosses = action.payload
      console.log(state.bosses);
    }
  }
});

export const {
  setRosterCharacters,
} = rosterStateSlice.actions;

export default rosterStateSlice.reducer;
