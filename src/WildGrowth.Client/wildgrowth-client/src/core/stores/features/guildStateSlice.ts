import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import localStorageConfig from "../../configs/localStorageConfig.ts";
import GuildOptionsModel from "../../models/guild/GuildOptionsModel.ts";

type guildState = {
  guildId: string | null,
  guildOptions: GuildOptionsModel[]
};

const initialState: guildState = {
  guildId: localStorage.getItem(localStorageConfig.guildKey) === "undefined"
    ? null
    : localStorage.getItem(localStorageConfig.guildKey),
  guildOptions: []
};

export const guildStateSlice = createSlice({
  name: 'guildState',
  initialState,
  reducers: {
    setGuildId: (state, action: PayloadAction<string | null>) => {
      state.guildId = action.payload;

      state.guildId
        ? localStorage.setItem(localStorageConfig.guildKey, state.guildId)
        : localStorage.removeItem(localStorageConfig.guildKey);
    },
    setGuildOptions: (state, action: PayloadAction<GuildOptionsModel[]>) => {
      state.guildOptions = action.payload;

      if (!state.guildId)
        state.guildId = state.guildOptions[0].value;
    }
  }
});

export const {
  setGuildId,
  setGuildOptions
} = guildStateSlice.actions;

export default guildStateSlice.reducer;
