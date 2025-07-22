import { baseService } from "./abstractions/baseService.ts";
import UserModel from "../models/user/UserModel.ts";

const baseServicePath = '/users';

const get = async () => {
  return await baseService.postRequest<UserModel, never>(`${baseServicePath}/me`);
};

export const userService = {
  get
};
