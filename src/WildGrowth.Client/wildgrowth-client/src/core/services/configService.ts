import ClassModel from "@/core/models/config/ClassModel.ts";
import ConfigurationListModel from "@/core/models/config/ConfigurationListModel.ts";
import RaidModel from "@/core/models/config/RaidModel.ts";
import { baseService } from "@/core/services/abstractions/baseService.ts";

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
