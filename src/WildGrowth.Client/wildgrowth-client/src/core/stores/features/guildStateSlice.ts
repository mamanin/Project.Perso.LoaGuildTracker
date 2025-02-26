import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import localStorageConfig from "../../configs/localStorageConfig.ts";
import GuildOptionsModel from "../../models/guild/GuildOptionsModel.ts";

type guildState = {
  guildId: string | null,
  guildOptions: GuildOptionsModel[],
  charactersInGuild: string[]
};

const initialState: guildState = {
  guildId: localStorage.getItem(localStorageConfig.guildKey) === "undefined"
    ? null
    : localStorage.getItem(localStorageConfig.guildKey),
  guildOptions: [],
  charactersInGuild: []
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
    },
    setCharactersInGuild: (state, action: PayloadAction<string[]>) => {
      state.charactersInGuild = action.payload;
    }
  }
});

export const {
  setGuildId,
  setGuildOptions,
  setCharactersInGuild
} = guildStateSlice.actions;

export default guildStateSlice.reducer;
