import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SnackbarStateModel from '../../models/common/SnackbarStateModel.ts';

type appState = {
  pageView: string;
  snackbarState: SnackbarStateModel;
};

const initialState: appState = {
  pageView: "/app/tracker",
  snackbarState: {
    isOpen: false
  }
};

export const appStateSlice = createSlice({
  name: "appState",
  initialState,
  reducers: {
    setPageView: (state, action: PayloadAction<string>) => {
      state.pageView = action.payload;
    },
    setSnackbarState: (state, action: PayloadAction<SnackbarStateModel>) => {
      state.snackbarState = action.payload;
    },
    closeSnackbarState: (state) => {
      state.snackbarState.isOpen = false;
    }
  }
});

export const {
  setPageView,
  setSnackbarState,
  closeSnackbarState
} = appStateSlice.actions;

export default appStateSlice.reducer;