import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import type ClassModel from '@/core/models/config/ClassModel';
import type ConfigurationListModel from '@/core/models/config/ConfigurationListModel';
import type RaidModel from '@/core/models/config/RaidModel.ts';

type configState = {
  classes: ClassModel[];
  raids: RaidModel[];
};

const initialState: configState = {
  classes: [],
  raids: [],
};

export const configStateSlice = createSlice({
  initialState,
  name: 'configState',
  reducers: {
    setClassesState: (state, action: PayloadAction<ConfigurationListModel<ClassModel>>) => {
      state.classes = action.payload.items;
    },
    setRaidsState: (state, action: PayloadAction<ConfigurationListModel<RaidModel>>) => {
      state.raids = action.payload.items;
    },
  },
});

export const { setClassesState, setRaidsState } = configStateSlice.actions;

export default configStateSlice.reducer;
