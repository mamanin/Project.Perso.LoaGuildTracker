import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SelectOptionsModel from '../../models/common/SelectOptionsModel.ts';

type trackerState = {
  isSelecting: boolean,
  guild: SelectOptionsModel<string>,
  guildOptions: SelectOptionsModel<string>[]
};

const initialState: trackerState = {
  isSelecting: false,
  guild: {
    value: '',
    label: ''
  },
  guildOptions: []
};

export const trackerStateSlice = createSlice({
  name: 'trackerState',
  initialState,
  reducers: {
    setOpenSelector: (state, action: PayloadAction<boolean>) => {
      state.isSelecting = action.payload;
    },
    setGuild: (state, action: PayloadAction<SelectOptionsModel<string>>) => {
      state.guild = action.payload;
    },
    setGuildOptions: (state, action: PayloadAction<SelectOptionsModel<string>[]>) => {
      state.guildOptions = action.payload;
    }
  }
});

export const {
  setOpenSelector,
  setGuild,
  setGuildOptions
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
