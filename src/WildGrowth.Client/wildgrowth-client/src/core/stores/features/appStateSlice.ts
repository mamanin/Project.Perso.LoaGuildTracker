import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SnackbarStateModel from '../../models/common/SnackbarStateModel.ts';

type appState = {
  pageView: string;
  isSidebarCollapsed: boolean;
  snackbar: SnackbarStateModel;
};

const initialState: appState = {
  pageView: "guild-tracker",
  isSidebarCollapsed: true,
  snackbar: {
    isOpen: false
  }
};

export const appStateSlice = createSlice({
  name: 'appState',
  initialState,
  reducers: {
    setPageViewState: (state, action: PayloadAction<string>) => {
      console.log("Setting page view state to:", action.payload);
      state.pageView = action.payload;
    },
    setIsSidebarCollapsedState: (state) => {
      state.isSidebarCollapsed = !state.isSidebarCollapsed;
    },
    setSnackbarState: (state, action: PayloadAction<SnackbarStateModel>) => {
      state.snackbar = action.payload;
    },
    closeSnackbarState: (state) => {
      state.snackbar.isOpen = false;
    }
  }
});

export const {
  setPageViewState,
  setIsSidebarCollapsedState,
  setSnackbarState,
  closeSnackbarState
} = appStateSlice.actions;

export default appStateSlice.reducer;
