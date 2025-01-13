import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import ClassModel from '../../models/config/ClassModel.ts';
import RaidModel from '../../models/config/RaidModel.ts';

type configState = {
  classes: ClassModel[];
  raids: RaidModel[];
};

const initialState: configState = {
  classes: [],
  raids: []
};

export const configStateSlice = createSlice({
  name: 'configState',
  initialState,
  reducers: {
    setClasses: (state, action: PayloadAction<ClassModel[]>) => {
      state.classes = action.payload;
    },
    setRaids: (state, action: PayloadAction<RaidModel[]>) => {
      state.raids = action.payload;
    }
  }
});

export const {
  setClasses,
  setRaids
} = configStateSlice.actions;

export default configStateSlice.reducer;
