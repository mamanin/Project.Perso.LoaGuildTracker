import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SelectOptionsModel from '../../models/common/SelectOptionsModel.ts';
import localStorageConfig from "../../configs/localStorageConfig.ts";

type commonState = {
  guildId: string | null,
  guildOptions: SelectOptionsModel<string>[]
};

const initialState: commonState = {
  guildId: localStorage.getItem(localStorageConfig.guildKey) === "undefined"
    ? null
    : localStorage.getItem(localStorageConfig.guildKey),
  guildOptions: []
};
console.log("localStorage.getItem(localStorageConfig.guildKey)", localStorage.getItem(localStorageConfig.guildKey));

export const commonStateSlice = createSlice({
  name: 'commonState',
  initialState,
  reducers: {
    setGuildId: (state, action: PayloadAction<string>) => {
      state.guildId = action.payload;
      localStorage.setItem(localStorageConfig.guildKey, state.guildId);
    },
    setGuildOptions: (state, action: PayloadAction<SelectOptionsModel<string>[]>) => {
      state.guildOptions = action.payload;

      if (!state.guildId)
        state.guildId = state.guildOptions[0].value;
    }
  }
});

export const {
  setGuildId,
  setGuildOptions
} = commonStateSlice.actions;

export default commonStateSlice.reducer;
