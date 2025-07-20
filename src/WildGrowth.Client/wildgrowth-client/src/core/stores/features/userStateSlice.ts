import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import UserModel from "../../models/user/UserModel.ts";

type userState = {
  user?: UserModel, // TODO: use context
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
