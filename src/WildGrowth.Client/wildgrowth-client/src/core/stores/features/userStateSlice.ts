import UserModel from "@/core/models/user/UserModel.ts";
import { createSlice, PayloadAction } from '@reduxjs/toolkit';

type userState = {
  user?: UserModel,
  // TODO: add raid preferences
};

const initialState: userState = {
  user: undefined
};

export const userStateSlice = createSlice({
  name: 'userState',
  initialState,
  reducers: {
    setUser: (state, action: PayloadAction<UserModel>) => {
      state.user = action.payload;
    }
  }
});

export const {
  setUser
} = userStateSlice.actions;

export default userStateSlice.reducer;
