import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SelectOptionsModel from '../../models/common/SelectOptionsModel.ts';

type trackerState = {
  isSelecting: boolean,
  guild: SelectOptionsModel<string>
};

const initialState: trackerState = {
  isSelecting: false,
  guild: {
    value: '',
    label: ''
  }
};

export const trackerStateSlice = createSlice({
  name: 'trackerState',
  initialState,
  reducers: {
    setOpenSelector: (state, action: PayloadAction<boolean>) => {
      state.isSelecting = action;
    },
    setGuild: (state, action: PayloadAction<SelectOptionsModel<string>>) => {
      state.guild = action.payload;
    }
  }
});

export const {
  setOpenSelector,
  setGuild
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;