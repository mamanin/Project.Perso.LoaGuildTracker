import type UserModel from '@/core/models/user/UserModel.ts';
import { baseService } from '@/core/services/abstractions/baseService.ts';

const baseServicePath = '/users';

const get = async () => {
  return await baseService.postRequest<UserModel, never>(`${baseServicePath}/me`);
};

export const userService = {
  get,
};
