import { configureStore } from '@reduxjs/toolkit';
import appStateSlice from '@/core/stores/features/appStateSlice';
import configStateSlice from '@/core/stores/features/configStateSlice';
import guildStateSlice from '@/core/stores/features/guildStateSlice';
import rosterStateSlice from '@/core/stores/features/rosterStateSlice';
import trackerStateSlice from '@/core/stores/features/trackerStateSlice';
import userStateSlice from '@/core/stores/features/userStateSlice';

export const store = configureStore({
  reducer: {
    appState: appStateSlice,
    configState: configStateSlice,
    guildState: guildStateSlice,
    rosterState: rosterStateSlice,
    trackerState: trackerStateSlice,
    userState: userStateSlice,
  },
});

export type RootState = ReturnType<typeof store.getState>;
