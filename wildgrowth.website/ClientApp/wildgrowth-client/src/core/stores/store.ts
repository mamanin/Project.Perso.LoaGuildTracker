import { configureStore } from '@reduxjs/toolkit';
import appStateSlice from './features/appStateSlice';
import trackerStateSlice from './features/trackerStateSlice';

export const store = configureStore({
  reducer: {
    appState: appStateSlice,
    trackerState: trackerStateSlice
  }
});

export type RootState = ReturnType<typeof store.getState>;
