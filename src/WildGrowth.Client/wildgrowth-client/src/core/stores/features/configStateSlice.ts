import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import ClassModel from '../../models/config/ClassModel.ts';
import RaidModel from '../../models/config/RaidModel.ts';
import ConfigurationListModel from "../../models/config/ConfigurationListModel.ts";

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
