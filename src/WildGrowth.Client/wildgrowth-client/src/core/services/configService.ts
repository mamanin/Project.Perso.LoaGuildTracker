import RaidModel from '../models/config/RaidModel.ts';
import ClassModel from '../models/config/ClassModel.ts';
import { baseService } from "./abstractions/baseService.ts";
import ConfigurationListModel from "../models/config/ConfigurationListModel.ts";

const baseServicePath = '/configs';

const getClasses = async () => {
  return await baseService.getRequest<ConfigurationListModel<ClassModel>>(`${baseServicePath}/classes`);
};

const getRaids = async () => {
  return await baseService.getRequest<ConfigurationListModel<RaidModel>>(`${baseServicePath}/raids`);
};

export const configService = {
  getClasses,
  getRaids
};
