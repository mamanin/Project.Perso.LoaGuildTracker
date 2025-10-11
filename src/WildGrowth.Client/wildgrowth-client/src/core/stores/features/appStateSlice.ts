import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import type SnackbarStateModel from '@/core/models/common/SnackbarStateModel.ts';

type appState = {
  pageView: string;
  isSidebarCollapsed: boolean;
  snackbar: SnackbarStateModel;
};

const initialState: appState = {
  isSidebarCollapsed: true,
  pageView: 'guild-tracker',
  snackbar: {
    isOpen: false,
  },
};

export const appStateSlice = createSlice({
  initialState,
  name: 'appState',
  reducers: {
    closeSnackbarState: state => {
      state.snackbar.isOpen = false;
    },
    setIsSidebarCollapsedState: state => {
      state.isSidebarCollapsed = !state.isSidebarCollapsed;
    },
    setPageViewState: (state, action: PayloadAction<string>) => {
      state.pageView = action.payload;
    },
    setSnackbarState: (state, action: PayloadAction<SnackbarStateModel>) => {
      state.snackbar = action.payload;
    },
  },
});

export const {
  setPageViewState,
  setIsSidebarCollapsedState,
  setSnackbarState,
  closeSnackbarState,
} = appStateSlice.actions;

export default appStateSlice.reducer;
