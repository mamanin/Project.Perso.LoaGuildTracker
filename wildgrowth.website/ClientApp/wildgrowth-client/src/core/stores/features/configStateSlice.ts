import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import ClassesModel from '../../models/config/ClassesModel.ts';
import BossesModel from '../../models/config/BossesModel.ts';

type configState = {
  classes: ClassesModel[];
  bosses: BossesModel[];
};

const initialState: configState = {
  classes: [],
  bosses: []
};

export const configStateSlice = createSlice({
  name: 'configState',
  initialState,
  reducers: {
    setClasses: (state, action: PayloadAction<ClassesModel[]>) => {
      state.classes = action.payload;
    },
    setBosses: (state, action: PayloadAction<BossesModel[]>) => {
      state.bosses = action.payload
    }
  }
});

export const {
  setClasses,
  setBosses
} = configStateSlice.actions;

export default configStateSlice.reducer;
