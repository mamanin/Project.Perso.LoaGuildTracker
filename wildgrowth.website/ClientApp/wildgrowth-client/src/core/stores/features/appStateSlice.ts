import { createSlice, PayloadAction } from '@reduxjs/toolkit';

type appState = {
  pageView: string;
};

const initialState: appState = {
  pageView: "/app/tracker"
};

export const appStateSlice = createSlice({
  name: "appState",
  initialState,
  reducers: {
    setPageView: (state, action: PayloadAction<string>) => {
      state.pageView = action.payload;
    }
  }
});

export const {
  setPageView,
} = appStateSlice.actions;

export default appStateSlice.reducer;