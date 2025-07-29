import appStateSlice from "@/core/stores/features/appStateSlice";
import configStateSlice from "@/core/stores/features/configStateSlice";
import guildStateSlice from "@/core/stores/features/guildStateSlice";
import rosterStateSlice from "@/core/stores/features/rosterStateSlice";
import trackerStateSlice from "@/core/stores/features/trackerStateSlice";
import userStateSlice from "@/core/stores/features/userStateSlice";
import { configureStore } from "@reduxjs/toolkit";

export const store = configureStore({
  reducer: {
    appState: appStateSlice,
    guildState: guildStateSlice,
    configState: configStateSlice,
    rosterState: rosterStateSlice,
    trackerState: trackerStateSlice,
    userState: userStateSlice
  }
});

export type RootState = ReturnType<typeof store.getState>;
