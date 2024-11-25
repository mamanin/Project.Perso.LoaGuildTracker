import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import ClassModel from '../../models/config/ClassModel.ts';
import BossModel from '../../models/config/BossModel.ts';

type configState = {
  classes: ClassModel[];
  bosses: BossModel[];
};

const initialState: configState = {
  classes: [],
  bosses: []
};

export const configStateSlice = createSlice({
  name: 'configState',
  initialState,
  reducers: {
    setClasses: (state, action: PayloadAction<ClassModel[]>) => {
      state.classes = action.payload;
    },
    setBosses: (state, action: PayloadAction<BossModel[]>) => {
      state.bosses = action.payload;
    }
  }
});

export const {
  setClasses,
  setBosses
} = configStateSlice.actions;

export default configStateSlice.reducer;
