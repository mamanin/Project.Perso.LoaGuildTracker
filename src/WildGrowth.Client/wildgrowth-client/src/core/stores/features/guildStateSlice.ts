import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import constantsConfig from '@/core/configs/constantsConfig';
import type GuildOptionsModel from '@/core/models/guild/GuildOptionsModel.ts';

type guildState = {
  guildId?: string;
  guildOptions?: GuildOptionsModel[];
};

const initialState: guildState = {
  guildId: localStorage.getItem(constantsConfig.localStorage.guildKey) ?? undefined,
};

export const guildStateSlice = createSlice({
  initialState,
  name: 'guildState',
  reducers: {
    setGuildIdState: (state, action: PayloadAction<string | undefined>) => {
      state.guildId = action.payload;

      if (state.guildId) localStorage.setItem(constantsConfig.localStorage.guildKey, state.guildId);
      else localStorage.removeItem(constantsConfig.localStorage.guildKey);
    },
    setGuildOptionsState: (state, action: PayloadAction<GuildOptionsModel[]>) => {
      state.guildOptions = action.payload;
    },
  },
});

export const { setGuildIdState, setGuildOptionsState } = guildStateSlice.actions;

export default guildStateSlice.reducer;
