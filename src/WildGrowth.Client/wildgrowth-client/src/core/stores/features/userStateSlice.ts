import { createSlice, type PayloadAction } from '@reduxjs/toolkit';
import type UserModel from '@/core/models/user/UserModel.ts';

type userState = {
  user?: UserModel;
  // TODO: add raid preferences
};

const initialState: userState = {
  user: undefined,
};

export const userStateSlice = createSlice({
  initialState,
  name: 'userState',
  reducers: {
    setUser: (state, action: PayloadAction<UserModel>) => {
      state.user = action.payload;
    },
  },
});

export const { setUser } = userStateSlice.actions;

export default userStateSlice.reducer;
