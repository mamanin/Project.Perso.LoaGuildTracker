import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SelectOptionsModel from '../../models/common/SelectOptionsModel.ts';
import localStorageConfig from "../../configs/localStorageConfig.ts";

type commonState = {
  guild?: string,
  guildOptions: SelectOptionsModel<string>[]
};

const initialState: commonState = {
  guild: localStorage.getItem(localStorageConfig.guildKey) || undefined,
  guildOptions: []
};

export const commonStateSlice = createSlice({
  name: 'commonState',
  initialState,
  reducers: {
    setGuild: (state, action: PayloadAction<string>) => {
      state.guild = action.payload;
      localStorage.setItem(localStorageConfig.guildKey, state.guild);
    },
    setGuildOptions: (state, action: PayloadAction<SelectOptionsModel<string>[]>) => {
      state.guildOptions = action.payload;

      if (!state.guild)
        state.guild = state.guildOptions[0].value;
    }
  }
});

export const {
  setGuild,
  setGuildOptions
} = commonStateSlice.actions;

export default commonStateSlice.reducer;
