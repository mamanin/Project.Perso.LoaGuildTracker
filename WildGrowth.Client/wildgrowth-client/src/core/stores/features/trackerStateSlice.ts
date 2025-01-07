import { createSlice, PayloadAction } from '@reduxjs/toolkit';

type trackerState = {
  isSelecting: boolean,
};

const initialState: trackerState = {
  isSelecting: false,
};

export const trackerStateSlice = createSlice({
  name: 'trackerState',
  initialState,
  reducers: {
    setOpenSelector: (state, action: PayloadAction<boolean>) => {
      state.isSelecting = action.payload;
    }
  }
});

export const {
  setOpenSelector,
} = trackerStateSlice.actions;

export default trackerStateSlice.reducer;
