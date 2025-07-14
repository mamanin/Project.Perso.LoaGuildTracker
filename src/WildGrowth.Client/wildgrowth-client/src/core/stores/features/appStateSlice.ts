import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SnackbarStateModel from '../../models/common/SnackbarStateModel.ts';
import routesConfig from "../../configs/routesConfig.ts";

type appState = {
  pageView: string;
  isSidebarCollapsed: boolean;
  snackbar: SnackbarStateModel;
};

const initialState: appState = {
  pageView: `/${routesConfig.APP.BASE}/${routesConfig.APP.TRACKER}`,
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
