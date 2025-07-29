import constantsConfig from '@/core/configs/constantsConfig';
import GuildOptionsModel from "@/core/models/guild/GuildOptionsModel.ts";
import { createSlice, PayloadAction } from '@reduxjs/toolkit';

type guildState = {
  guildId?: string | undefined,
  guildOptions: GuildOptionsModel[],
};

const initialState: guildState = {
  guildId: localStorage.getItem(constantsConfig.localStorage.guildKey) ?? undefined,
  guildOptions: []
};

export const guildStateSlice = createSlice({
  name: 'guildState',
  initialState,
  reducers: {
    setGuildIdState: (state, action: PayloadAction<string | undefined>) => {
      state.guildId = action.payload;

      if (state.guildId)
        localStorage.setItem(constantsConfig.localStorage.guildKey, state.guildId);
      else
        localStorage.removeItem(constantsConfig.localStorage.guildKey);
    },
    setGuildOptionsState: (state, action: PayloadAction<GuildOptionsModel[]>) => {
      state.guildOptions = action.payload;
    }
  }
});

export const {
  setGuildIdState,
  setGuildOptionsState
} = guildStateSlice.actions;

export default guildStateSlice.reducer;
