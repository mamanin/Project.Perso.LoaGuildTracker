import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import GuildOptionsModel from "../../models/guild/GuildOptionsModel.ts";
import constantsConfig from "../../configs/constantsConfig.ts";

type guildState = {
  guildId: string | null,
  guildOptions: GuildOptionsModel[],
  charactersInGuild: string[] // TODO: not in store
};

const initialState: guildState = {
  guildId: localStorage.getItem(constantsConfig.localStorage.guildKey) === "undefined"
    ? null
    : localStorage.getItem(constantsConfig.localStorage.guildKey),
  guildOptions: [],
  charactersInGuild: []
};

export const guildStateSlice = createSlice({
  name: 'guildState',
  initialState,
  reducers: {
    setGuildId: (state, action: PayloadAction<string | null>) => {
      state.guildId = action.payload;

      if (state.guildId !== null)
        localStorage.setItem(constantsConfig.localStorage.guildKey, state.guildId);
      else
        localStorage.removeItem(constantsConfig.localStorage.guildKey);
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
