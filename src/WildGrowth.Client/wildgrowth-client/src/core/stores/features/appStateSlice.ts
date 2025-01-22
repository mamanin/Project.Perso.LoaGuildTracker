import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import SnackbarStateModel from '../../models/common/SnackbarStateModel.ts';
import routesConfig from "../../configs/routesConfig.ts";

type appState = {
  pageView: string;
  isSidebarCollapsed: boolean;
  snackbarState: SnackbarStateModel;
};

const initialState: appState = {
  pageView: `/${routesConfig.APP.BASE}/${routesConfig.APP.TRACKER}`,
  isSidebarCollapsed: true,
  snackbarState: {
    isOpen: false
  }
};

export const appStateSlice = createSlice({
  name: 'appState',
  initialState,
  reducers: {
    setPageView: (state, action: PayloadAction<string>) => {
      state.pageView = action.payload;
    },
    setIsSidebarCollapsed: (state) => {
      state.isSidebarCollapsed = !state.isSidebarCollapsed;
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
  setIsSidebarCollapsed,
  setSnackbarState,
  closeSnackbarState
} = appStateSlice.actions;

export default appStateSlice.reducer;
