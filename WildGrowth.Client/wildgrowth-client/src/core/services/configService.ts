import BossModel from '../models/config/BossModel.ts';
import ClassModel from '../models/config/ClassModel.ts';
import { baseService } from "./baseService.ts";
import ConfigurationListModel from "../models/common/ConfigurationListModel.ts";

const baseServicePath = '/configs';

const getClasses = async () => {
  return await baseService.getRequest<ConfigurationListModel<ClassModel>>(`${baseServicePath}/classes`);
};

const getBosses = async () => {
  return await baseService.getRequest<ConfigurationListModel<BossModel>>(`${baseServicePath}/raids`);
};

export const configService = {
  getClasses,
  getBosses
};
