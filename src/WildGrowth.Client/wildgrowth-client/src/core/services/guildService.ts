import { baseService } from "./baseService.ts";
import UserTrackerModel from "../models/tracker/UserTrackerModel.ts";
import DictionaryItemModel from "../models/common/DictionaryItemModel.ts";
import GuildDetailsModel from "../models/guild/GuildDetailsModel.ts";
import CreateGuildModel from "../models/guild/CreateGuildModel.ts";
import RegisterToGuildModel from "../models/guild/RegisterToGuildModel.ts";

const baseServicePath = '/guilds';

const getGuilds = async () => {
  return await baseService.getRequest<DictionaryItemModel<string>>(baseServicePath);
};

const getGuildUserCharacters = async (guildId: string) => {
  return await baseService.getRequest<DictionaryItemModel<string>>(`${baseServicePath}/${guildId}/user-characters`);
};

const getGuildTrackers = async (guildId: string) => {
  return await baseService.getRequest<UserTrackerModel[]>(`${baseServicePath}/${guildId}/trackers`);
};

const createGuild = async (guild: CreateGuildModel) => {
  return await baseService.postRequest<GuildDetailsModel, CreateGuildModel>(baseServicePath, guild);
};

const registerToGuild = async (registerToGuild: RegisterToGuildModel) => {
  return await baseService.postRequest<GuildDetailsModel, RegisterToGuildModel>(`${baseServicePath}/register`, registerToGuild);
};

export const guildService = {
  getGuilds,
  getGuildUserCharacters,
  getGuildTrackers,
  createGuild,
  registerToGuild
};
