import { configureStore } from '@reduxjs/toolkit';
import appStateSlice from './features/appStateSlice';
import configStateSlice from './features/configStateSlice.ts';
import trackerStateSlice from './features/trackerStateSlice';
import rosterStateSlice from './features/rosterStateSlice.ts';

export const store = configureStore({
  reducer: {
    appState: appStateSlice,
    configState: configStateSlice,
    rosterState: rosterStateSlice,
    trackerState: trackerStateSlice,
  }
});

export type RootState = ReturnType<typeof store.getState>;
