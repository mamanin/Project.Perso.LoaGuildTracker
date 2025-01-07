import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SelectOptionsModel from '../../models/common/SelectOptionsModel.ts';
import localStorageConfig from "../../configs/localStorageConfig.ts";

type trackerState = {
  isSelecting: boolean,
  guild?: string,
  guildOptions: SelectOptionsModel<string>[]
};

const initialState: trackerState = {
  isSelecting: false,
  guild: localStorage.getItem(localStorageConfig.guildKey) || undefined,
  guildOptions: []
};

export const trackerStateSlice = createSlice({
  name: 'trackerState',
  initialState,
  reducers: {
    setOpenSelector: (state, action: PayloadAction<boolean>) => {
      state.isSelecting = action.payload;
    },
    setGuild: (state, action: PayloadAction<string>) => {
      state.guild = action.payload;
      localStorage.setItem(localStorageConfig.guildKey, state.guild);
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
