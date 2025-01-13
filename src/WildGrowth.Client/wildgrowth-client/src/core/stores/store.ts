import { configureStore } from '@reduxjs/toolkit';
import appStateSlice from './features/appStateSlice';
import configStateSlice from './features/configStateSlice.ts';
import trackerStateSlice from './features/trackerStateSlice';
import rosterStateSlice from './features/rosterStateSlice.ts';
import commonStateSlice from "./features/commonStateSlice.ts";
import userStateSlice from "./features/userStateSlice.ts";

export const store = configureStore({
  reducer: {
    appState: appStateSlice,
    commonState: commonStateSlice,
    configState: configStateSlice,
    rosterState: rosterStateSlice,
    trackerState: trackerStateSlice,
    userState: userStateSlice
  }
});

export type RootState = ReturnType<typeof store.getState>;
