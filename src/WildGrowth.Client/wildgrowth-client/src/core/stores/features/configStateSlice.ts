import ClassModel from '@/core/models/config/ClassModel';
import ConfigurationListModel from '@/core/models/config/ConfigurationListModel';
import RaidModel from "@/core/models/config/RaidModel.ts";
import { createSlice, PayloadAction } from '@reduxjs/toolkit';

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
    setClassesState: (state, action: PayloadAction<ConfigurationListModel<ClassModel>>) => {
      state.classes = action.payload.items;
    },
    setRaidsState: (state, action: PayloadAction<ConfigurationListModel<RaidModel>>) => {
      state.raids = action.payload.items;
    }
  }
});

export const {
  setClassesState,
  setRaidsState
} = configStateSlice.actions;

export default configStateSlice.reducer;
